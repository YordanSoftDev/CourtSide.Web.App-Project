namespace CourtSide.Services.Tests
{
    using AutoMapper;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging.Abstractions;

    using Moq;
    using MockQueryable;

    using CourtSide.Common.MatchEnumerations;
    using CourtSide.Common.TournamentEnumerations;
    using CourtSide.Data.Models;
    using CourtSide.Data.Repository.Contracts;
    using CourtSide.Services.Core.Mappings;
    using CourtSide.Services.Core.Services;
    using CourtSide.ViewModels.Players;

    using Player = CourtSide.Data.Models.Player;

    [TestFixture]
    public class PlayerServiceTests
    {
        private Mock<IPlayerRepository> playerRepository = null!;
        private Mock<ITournamentRepository> tournamentRepository = null!;
        private Mock<IMapper> mapper = null!;
        private PlayerService service = null!;

        [SetUp]
        public void Setup()
        {
            this.playerRepository = new Mock<IPlayerRepository>();
            this.tournamentRepository = new Mock<ITournamentRepository>();
            this.mapper = new Mock<IMapper>();

            MapperConfiguration configuration = new(
                config => config.AddProfile<PlayerProfile>(),
                NullLoggerFactory.Instance);
            this.mapper.Setup(mapper => mapper.ConfigurationProvider).Returns(configuration);

            this.service = new PlayerService(
                this.playerRepository.Object,
                this.tournamentRepository.Object,
                this.mapper.Object,
                NullLogger<PlayerService>.Instance);
        }

        [Test]
        public async Task CreatePlayerAsync_AddsMappedPlayerAndReturnsItsId()
        {
            PlayerFormViewModel form = new();
            Player player = CreatePlayer(Guid.NewGuid(), "Carlos", "Alcaraz", Gender.Male);
            this.mapper.Setup(mapper => mapper.Map<Player>(form)).Returns(player);
            this.playerRepository.Setup(repository => repository.AddAsync(player)).Returns(Task.CompletedTask);
            this.playerRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            Guid result = await this.service.CreatePlayerAsync(form);

            Assert.That(result, Is.EqualTo(player.Id));
            this.playerRepository.Verify(repository => repository.AddAsync(player), Times.Once);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task UpdatePlayerAsync_WhenPlayerExists_MapsChangesAndSaves()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            PlayerFormViewModel form = new();
            this.playerRepository.Setup(repository => repository.All()).Returns(new List<Player> { player }.BuildMock());
            this.mapper.Setup(mapper => mapper.Map(form, player)).Returns(player);
            this.playerRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.UpdatePlayerAsync(playerId, form);

            Assert.That(result, Is.True);
            this.mapper.Verify(mapper => mapper.Map(form, player), Times.Once);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task UpdatePlayerAsync_WhenPlayerDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.playerRepository.Setup(repository => repository.All()).Returns(new List<Player>().BuildMock());

            bool result = await this.service.UpdatePlayerAsync(Guid.NewGuid(), new PlayerFormViewModel());

            Assert.That(result, Is.False);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeletePlayerAsync_WhenPlayerExists_SoftDeletesAndSaves()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player> { player }.BuildMock());
            this.playerRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.SoftDeletePlayerAsync(playerId);

            Assert.That(result, Is.True);
            this.playerRepository.Verify(repository => repository.SoftDelete(player), Times.Once);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task SoftDeletePlayerAsync_WhenPlayerIsAlreadyDeleted_ReturnsTrueWithoutSavingAgain()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male, isDeleted: true);
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player> { player }.BuildMock());

            bool result = await this.service.SoftDeletePlayerAsync(playerId);

            Assert.That(result, Is.True);
            this.playerRepository.Verify(repository => repository.SoftDelete(It.IsAny<Player>()), Times.Never);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeletePlayerAsync_WhenPlayerDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player>().BuildMock());

            bool result = await this.service.SoftDeletePlayerAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task SoftDeletePlayerAsync_WhenDatabaseRejectsDelete_ThrowsDescriptiveException()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            DbUpdateException databaseException = new("Delete rejected");
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player> { player }.BuildMock());
            this.playerRepository.Setup(repository => repository.SaveChangesAsync()).ThrowsAsync(databaseException);

            InvalidOperationException exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await this.service.SoftDeletePlayerAsync(playerId))!;

            Assert.That(exception.Message, Does.Contain("associated coach(es) records"));
            Assert.That(exception.InnerException, Is.SameAs(databaseException));
        }

        [Test]
        public async Task HardDeletePlayerAsync_WhenPlayerExists_RemovesAndSaves()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player> { player }.BuildMock());
            this.playerRepository.Setup(repository => repository.SaveChangesAsync()).ReturnsAsync(1);

            bool result = await this.service.HardDeletePlayerAsync(playerId);

            Assert.That(result, Is.True);
            this.playerRepository.Verify(repository => repository.Remove(player), Times.Once);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public async Task HardDeletePlayerAsync_WhenPlayerDoesNotExist_ReturnsFalseWithoutSaving()
        {
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player>().BuildMock());

            bool result = await this.service.HardDeletePlayerAsync(Guid.NewGuid());

            Assert.That(result, Is.False);
            this.playerRepository.Verify(repository => repository.Remove(It.IsAny<Player>()), Times.Never);
            this.playerRepository.Verify(repository => repository.SaveChangesAsync(), Times.Never);
        }

        [Test]
        public async Task HardDeletePlayerAsync_WhenDatabaseRejectsDelete_ThrowsDescriptiveException()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            DbUpdateException databaseException = new("Delete rejected");
            this.playerRepository.Setup(repository => repository.AllWithDeleted()).Returns(new List<Player> { player }.BuildMock());
            this.playerRepository.Setup(repository => repository.SaveChangesAsync()).ThrowsAsync(databaseException);

            InvalidOperationException exception = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await this.service.HardDeletePlayerAsync(playerId))!;

            Assert.That(exception.Message, Does.Contain("permanently deleted"));
            Assert.That(exception.InnerException, Is.SameAs(databaseException));
        }

        [Test]
        public async Task GetPlayerDetailsByIdAsync_WhenPlayerExists_ProjectsPlayerDetails()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Player> { player }.BuildMock());

            PlayerDetailsViewModel? result = await this.service.GetPlayerDetailsByIdAsync(playerId);

            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.Id, Is.EqualTo(playerId));
                Assert.That(result.FullName, Is.EqualTo("Carlos Alcaraz"));
                Assert.That(result.Country, Is.EqualTo("Spain"));
            });
        }

        [Test]
        public async Task GetPlayerDetailsByIdAsync_WhenPlayerDoesNotExist_ReturnsNull()
        {
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Player>().BuildMock());

            PlayerDetailsViewModel? result = await this.service.GetPlayerDetailsByIdAsync(Guid.NewGuid());

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetPlayerForEditByIdAsync_WhenPlayerExists_ProjectsEditableValues()
        {
            Guid playerId = Guid.NewGuid();
            Player player = CreatePlayer(playerId, "Carlos", "Alcaraz", Gender.Male);
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Player> { player }.BuildMock());

            PlayerFormViewModel? result = await this.service.GetPlayerForEditByIdAsync(playerId);

            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.FirstName, Is.EqualTo("Carlos"));
                Assert.That(result.LastName, Is.EqualTo("Alcaraz"));
                Assert.That(result.Rank, Is.EqualTo(1));
                Assert.That(result.CountryId, Is.EqualTo(player.CountryId));
                Assert.That(result.Birthplace, Is.EqualTo("El Palmar, Spain"));
            });
        }

        [Test]
        public async Task GetAllMensPlayersForIndexAsync_FiltersOrdersAndLimitsResults()
        {
            List<Player> players = Enumerable.Range(1, 101)
                .Select(rank => CreatePlayer(Guid.NewGuid(), $"Player{rank:D3}", "Male", Gender.Male, rank: rank))
                .ToList();
            players.Add(CreatePlayer(Guid.NewGuid(), "Excluded", "Female", Gender.Female, rank: 1));
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerInfoViewModel> result = await this.service.GetAllMensPlayersForIndexAsync();
            PlayerInfoViewModel[] actual = result.ToArray();

            Assert.That(actual, Has.Length.EqualTo(100));
            Assert.That(actual.Select(player => player.FullName), Does.Not.Contain("Excluded Female"));
            Assert.That(actual[0].Rank, Is.EqualTo(1));
            Assert.That(actual[^1].Rank, Is.EqualTo(100));
        }

        [Test]
        public async Task GetAllWomensPlayersForIndexAsync_ReturnsOnlyWomenByRank()
        {
            List<Player> players = new()
            {
                CreatePlayer(Guid.NewGuid(), "Second", "Woman", Gender.Female, rank: 2),
                CreatePlayer(Guid.NewGuid(), "Man", "Player", Gender.Male, rank: 1),
                CreatePlayer(Guid.NewGuid(), "First", "Woman", Gender.Female, rank: 1),
            };
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerInfoViewModel> result = await this.service.GetAllWomensPlayersForIndexAsync();
            PlayerInfoViewModel[] actual = result.ToArray();

            Assert.That(actual.Select(player => player.FullName), Is.EqualTo(new[] { "First Woman", "Second Woman" }));
        }

        [Test]
        public async Task GetPlayersForSelectAsync_ReturnsPlayersSortedByLastThenFirstName()
        {
            List<Player> players = new()
            {
                CreatePlayer(Guid.NewGuid(), "Zara", "Smith", Gender.Female),
                CreatePlayer(Guid.NewGuid(), "Carlos", "Alcaraz", Gender.Male),
                CreatePlayer(Guid.NewGuid(), "Anna", "Smith", Gender.Female),
            };
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerSelectItemViewModel> result = await this.service.GetPlayersForSelectAsync();

            Assert.That(result.Select(player => player.FullName), Is.EqualTo(new[] { "Carlos Alcaraz", "Anna Smith", "Zara Smith" }));
        }

        [Test]
        public async Task GetPlayersByTournamentIdAsync_WhenTournamentDoesNotExist_ReturnsEmpty()
        {
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament>().BuildMock());

            IEnumerable<PlayerSelectItemViewModel> result = await this.service.GetPlayersByTournamentIdAsync(Guid.NewGuid());

            Assert.That(result, Is.Empty);
            this.playerRepository.Verify(repository => repository.AllAsNoTracking(), Times.Never);
        }

        [TestCase("WTA 1000", Gender.Female)]
        [TestCase("ITF Women", Gender.Female)]
        [TestCase("ATP 500", Gender.Male)]
        [TestCase("ITF Men", Gender.Male)]
        public async Task GetPlayersByTournamentIdAsync_FiltersByTournamentType(string tournamentType, Gender gender)
        {
            Guid tournamentId = Guid.NewGuid();
            Tournament tournament = CreateTournament(tournamentId, tournamentType);
            List<Player> players = new()
            {
                CreatePlayer(Guid.NewGuid(), "Female", "Player", Gender.Female),
                CreatePlayer(Guid.NewGuid(), "Male", "Player", Gender.Male),
            };
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament> { tournament }.BuildMock());
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerSelectItemViewModel> result = await this.service.GetPlayersByTournamentIdAsync(tournamentId);

            Assert.That(result.Select(player => player.FullName), Is.EqualTo(new[] { $"{gender} Player" }));
        }

        [Test]
        public async Task GetPlayersByTournamentIdAsync_WhenTournamentTypeIsUnrecognized_ReturnsBothGenders()
        {
            Guid tournamentId = Guid.NewGuid();
            Tournament tournament = CreateTournament(tournamentId, "Other Tour");
            List<Player> players = new()
            {
                CreatePlayer(Guid.NewGuid(), "Female", "Player", Gender.Female),
                CreatePlayer(Guid.NewGuid(), "Male", "Player", Gender.Male),
            };
            this.tournamentRepository.Setup(repository => repository.AllAsNoTracking()).Returns(new List<Tournament> { tournament }.BuildMock());
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerSelectItemViewModel> result = await this.service.GetPlayersByTournamentIdAsync(tournamentId);

            Assert.That(result.Select(player => player.FullName), Is.EquivalentTo(new[] { "Female Player", "Male Player" }));
        }

        [TestCase("WTA", Gender.Female)]
        [TestCase("ATP", Gender.Male)]
        public async Task GetPlayersByTourAsync_FiltersByTourIgnoringCase(string tour, Gender gender)
        {
            List<Player> players = new()
            {
                CreatePlayer(Guid.NewGuid(), "Female", "Player", Gender.Female),
                CreatePlayer(Guid.NewGuid(), "Male", "Player", Gender.Male),
            };
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerSelectItemViewModel> result = await this.service.GetPlayersByTourAsync(tour.ToLowerInvariant());

            Assert.That(result.Select(player => player.FullName), Is.EqualTo(new[] { $"{gender} Player" }));
        }

        [TestCase("")]
        [TestCase("Other")]
        public async Task GetPlayersByTourAsync_WhenTourIsEmptyOrUnknown_ReturnsBothGenders(string tour)
        {
            List<Player> players = new()
            {
                CreatePlayer(Guid.NewGuid(), "Female", "Player", Gender.Female),
                CreatePlayer(Guid.NewGuid(), "Male", "Player", Gender.Male),
            };
            this.playerRepository.Setup(repository => repository.AllAsNoTracking()).Returns(players.BuildMock());

            IEnumerable<PlayerSelectItemViewModel> result = await this.service.GetPlayersByTourAsync(tour);

            Assert.That(result.Select(player => player.FullName), Is.EquivalentTo(new[] { "Female Player", "Male Player" }));
        }

        private static Player CreatePlayer(Guid id, string firstName, string lastName, Gender gender, int rank = 1, bool isDeleted = false)
        {
            return new Player
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                Gender = gender,
                Age = 22,
                Weight = "170 lbs/(77kg)",
                Height = "6'0\"/(183cm)",
                CountryId = Guid.NewGuid(),
                Country = new Country { Id = Guid.NewGuid(), Name = "Spain", CountryCode = "ESP" },
                Birthplace = "El Palmar, Spain",
                Rank = rank,
                Points = 1000,
                TournamentsPlayed = 12,
                IsDeleted = isDeleted,
            };
        }

        private static Tournament CreateTournament(Guid id, string tournamentType)
        {
            return new Tournament
            {
                Id = id,
                TournamentName = "Test Open",
                TournamentType = tournamentType,
                Discipline = "Singles",
                Location = "Spain",
                StartDate = new DateTime(2026, 1, 1),
                EndDate = new DateTime(2026, 1, 7),
                CourtSurface = CourtSurface.Hard,
                CourtEnvironment = CourtEnvironment.Outdoor,
                MatchFormat = MatchFormat.BestOfThree,
                TieBreakRule = TieBreakRule.StandardAllSets,
            };
        }
    }
}
