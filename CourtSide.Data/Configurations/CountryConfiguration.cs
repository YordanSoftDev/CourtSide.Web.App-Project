namespace CourtSide.Data.Configurations
{
    using CourtSide.Data.Models;
    using CourtSide.Data.Seeding;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.HasQueryFilter(c => c.IsDeleted == false);

            builder.HasData(DefaultCountries);
        }
        public static IEnumerable<Country> DefaultCountries =>
             new List<Country>
             {
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Afghanistan"),
                      Name = "Afghanistan",
                      CountryCode = "AFG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Albania"),
                      Name = "Albania",
                      CountryCode = "ALB"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Algeria"),
                      Name = "Algeria",
                      CountryCode = "ALG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Andorra"),
                      Name = "Andorra",
                      CountryCode = "AND"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Angola"),
                      Name = "Angola",
                      CountryCode = "ANG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Antigua and Barbuda"),
                      Name = "Antigua and Barbuda",
                      CountryCode = "ANT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Argentina"),
                      Name = "Argentina",
                      CountryCode = "ARG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Armenia"),
                      Name = "Armenia",
                      CountryCode = "ARM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Australia"),
                      Name = "Australia",
                      CountryCode = "AUS"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Austria"),
                      Name = "Austria",
                      CountryCode = "AUT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Azerbaijan"),
                      Name = "Azerbaijan",
                      CountryCode = "AZE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bahamas"),
                      Name = "Bahamas",
                      CountryCode = "BAH"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bahrain"),
                      Name = "Bahrain",
                      CountryCode = "BRN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bangladesh"),
                      Name = "Bangladesh",
                      CountryCode = "BAN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Barbados"),
                      Name = "Barbados",
                      CountryCode = "BAR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Belarus"),
                      Name = "Belarus",
                      CountryCode = "BLR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Belgium"),
                      Name = "Belgium",
                      CountryCode = "BEL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Belize"),
                      Name = "Belize",
                      CountryCode = "BIZ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Benin"),
                      Name = "Benin",
                      CountryCode = "BEN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bhutan"),
                      Name = "Bhutan",
                      CountryCode = "BHU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bolivia"),
                      Name = "Bolivia",
                      CountryCode = "BOL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bosnia and Herzegovina"),
                      Name = "Bosnia and Herzegovina",
                      CountryCode = "BIH"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Botswana"),
                      Name = "Botswana",
                      CountryCode = "BOT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Brazil"),
                      Name = "Brazil",
                      CountryCode = "BRA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Brunei"),
                      Name = "Brunei",
                      CountryCode = "BRU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Bulgaria"),
                      Name = "Bulgaria",
                      CountryCode = "BUL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Burkina Faso"),
                      Name = "Burkina Faso",
                      CountryCode = "BUR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Burundi"),
                      Name = "Burundi",
                      CountryCode = "BDI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Cabo Verde"),
                      Name = "Cabo Verde",
                      CountryCode = "CPV"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Cambodia"),
                      Name = "Cambodia",
                      CountryCode = "CAM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Cameroon"),
                      Name = "Cameroon",
                      CountryCode = "CMR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Canada"),
                      Name = "Canada",
                      CountryCode = "CAN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Central African Republic"),
                      Name = "Central African Republic",
                      CountryCode = "CAF"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Chad"),
                      Name = "Chad",
                      CountryCode = "CHA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Chile"),
                      Name = "Chile",
                      CountryCode = "CHI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_China"),
                      Name = "China",
                      CountryCode = "CHN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Colombia"),
                      Name = "Colombia",
                      CountryCode = "COL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Comoros"),
                      Name = "Comoros",
                      CountryCode = "COM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Congo (Brazzaville)"),
                      Name = "Congo (Brazzaville)",
                      CountryCode = "CGO"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Costa Rica"),
                      Name = "Costa Rica",
                      CountryCode = "CRC"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Côte d'Ivoire"),
                      Name = "Côte d'Ivoire",
                      CountryCode = "CIV"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Croatia"),
                      Name = "Croatia",
                      CountryCode = "CRO"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Cuba"),
                      Name = "Cuba",
                      CountryCode = "CUB"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Cyprus"),
                      Name = "Cyprus",
                      CountryCode = "CYP"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Czech Republic"),
                      Name = "Czech Republic",
                      CountryCode = "CZE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Democratic Republic of the Congo"),
                      Name = "Democratic Republic of the Congo",
                      CountryCode = "COD"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Denmark"),
                      Name = "Denmark",
                      CountryCode = "DEN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Djibouti"),
                      Name = "Djibouti",
                      CountryCode = "DJI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Dominica"),
                      Name = "Dominica",
                      CountryCode = "DMA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Dominican Republic"),
                      Name = "Dominican Republic",
                      CountryCode = "DOM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Ecuador"),
                      Name = "Ecuador",
                      CountryCode = "ECU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Egypt"),
                      Name = "Egypt",
                      CountryCode = "EGY"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_El Salvador"),
                      Name = "El Salvador",
                      CountryCode = "ESA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Equatorial Guinea"),
                      Name = "Equatorial Guinea",
                      CountryCode = "GEQ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Eritrea"),
                      Name = "Eritrea",
                      CountryCode = "ERI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Estonia"),
                      Name = "Estonia",
                      CountryCode = "EST"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Eswatini"),
                      Name = "Eswatini",
                      CountryCode = "SWZ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Ethiopia"),
                      Name = "Ethiopia",
                      CountryCode = "ETH"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Fiji"),
                      Name = "Fiji",
                      CountryCode = "FIJ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Finland"),
                      Name = "Finland",
                      CountryCode = "FIN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_France"),
                      Name = "France",
                      CountryCode = "FRA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Gabon"),
                      Name = "Gabon",
                      CountryCode = "GAB"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Gambia"),
                      Name = "Gambia",
                      CountryCode = "GAM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Georgia"),
                      Name = "Georgia",
                      CountryCode = "GEO"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Germany"),
                      Name = "Germany",
                      CountryCode = "GER"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Ghana"),
                      Name = "Ghana",
                      CountryCode = "GHA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Greece"),
                      Name = "Greece",
                      CountryCode = "GRE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Grenada"),
                      Name = "Grenada",
                      CountryCode = "GRN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Guatemala"),
                      Name = "Guatemala",
                      CountryCode = "GUA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Guinea"),
                      Name = "Guinea",
                      CountryCode = "GUI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Guinea-Bissau"),
                      Name = "Guinea-Bissau",
                      CountryCode = "GBS"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Guyana"),
                      Name = "Guyana",
                      CountryCode = "GUY"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Haiti"),
                      Name = "Haiti",
                      CountryCode = "HAI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Holy See"),
                      Name = "Holy See",
                      CountryCode = "VAT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Honduras"),
                      Name = "Honduras",
                      CountryCode = "HON"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Hungary"),
                      Name = "Hungary",
                      CountryCode = "HUN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Iceland"),
                      Name = "Iceland",
                      CountryCode = "ISL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_India"),
                      Name = "India",
                      CountryCode = "IND"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Indonesia"),
                      Name = "Indonesia",
                      CountryCode = "INA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Iran"),
                      Name = "Iran",
                      CountryCode = "IRI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Iraq"),
                      Name = "Iraq",
                      CountryCode = "IRQ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Ireland"),
                      Name = "Ireland",
                      CountryCode = "IRL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Israel"),
                      Name = "Israel",
                      CountryCode = "ISR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Italy"),
                      Name = "Italy",
                      CountryCode = "ITA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Jamaica"),
                      Name = "Jamaica",
                      CountryCode = "JAM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Japan"),
                      Name = "Japan",
                      CountryCode = "JPN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Jordan"),
                      Name = "Jordan",
                      CountryCode = "JOR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Kazakhstan"),
                      Name = "Kazakhstan",
                      CountryCode = "KAZ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Kenya"),
                      Name = "Kenya",
                      CountryCode = "KEN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Kiribati"),
                      Name = "Kiribati",
                      CountryCode = "KIR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Kuwait"),
                      Name = "Kuwait",
                      CountryCode = "KUW"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Kyrgyzstan"),
                      Name = "Kyrgyzstan",
                      CountryCode = "KGZ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Laos"),
                      Name = "Laos",
                      CountryCode = "LAO"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Latvia"),
                      Name = "Latvia",
                      CountryCode = "LAT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Lebanon"),
                      Name = "Lebanon",
                      CountryCode = "LBN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Lesotho"),
                      Name = "Lesotho",
                      CountryCode = "LES"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Liberia"),
                      Name = "Liberia",
                      CountryCode = "LBR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Libya"),
                      Name = "Libya",
                      CountryCode = "LBA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Liechtenstein"),
                      Name = "Liechtenstein",
                      CountryCode = "LIE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Lithuania"),
                      Name = "Lithuania",
                      CountryCode = "LTU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Luxembourg"),
                      Name = "Luxembourg",
                      CountryCode = "LUX"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Madagascar"),
                      Name = "Madagascar",
                      CountryCode = "MAD"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Malawi"),
                      Name = "Malawi",
                      CountryCode = "MAW"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Malaysia"),
                      Name = "Malaysia",
                      CountryCode = "MAS"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Maldives"),
                      Name = "Maldives",
                      CountryCode = "MDV"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Mali"),
                      Name = "Mali",
                      CountryCode = "MLI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Malta"),
                      Name = "Malta",
                      CountryCode = "MLT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Marshall Islands"),
                      Name = "Marshall Islands",
                      CountryCode = "MHL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Mauritania"),
                      Name = "Mauritania",
                      CountryCode = "MTN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Mauritius"),
                      Name = "Mauritius",
                      CountryCode = "MRI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Mexico"),
                      Name = "Mexico",
                      CountryCode = "MEX"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Micronesia"),
                      Name = "Micronesia",
                      CountryCode = "FSM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Moldova"),
                      Name = "Moldova",
                      CountryCode = "MDA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Monaco"),
                      Name = "Monaco",
                      CountryCode = "MON"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Mongolia"),
                      Name = "Mongolia",
                      CountryCode = "MGL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Montenegro"),
                      Name = "Montenegro",
                      CountryCode = "MNE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Morocco"),
                      Name = "Morocco",
                      CountryCode = "MAR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Mozambique"),
                      Name = "Mozambique",
                      CountryCode = "MOZ"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Myanmar (Burma)"),
                      Name = "Myanmar (Burma)",
                      CountryCode = "MYA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Namibia"),
                      Name = "Namibia",
                      CountryCode = "NAM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Nauru"),
                      Name = "Nauru",
                      CountryCode = "NRU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Nepal"),
                      Name = "Nepal",
                      CountryCode = "NEP"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Netherlands"),
                      Name = "Netherlands",
                      CountryCode = "NED"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_New Zealand"),
                      Name = "New Zealand",
                      CountryCode = "NZL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Nicaragua"),
                      Name = "Nicaragua",
                      CountryCode = "NCA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Niger"),
                      Name = "Niger",
                      CountryCode = "NIG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Nigeria"),
                      Name = "Nigeria",
                      CountryCode = "NGR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_North Korea"),
                      Name = "North Korea",
                      CountryCode = "PRK"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_North Macedonia"),
                      Name = "North Macedonia",
                      CountryCode = "MKD"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Norway"),
                      Name = "Norway",
                      CountryCode = "NOR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Oman"),
                      Name = "Oman",
                      CountryCode = "OMA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Pakistan"),
                      Name = "Pakistan",
                      CountryCode = "PAK"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Palau"),
                      Name = "Palau",
                      CountryCode = "PLW"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Palestine State"),
                      Name = "Palestine State",
                      CountryCode = "PLE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Panama"),
                      Name = "Panama",
                      CountryCode = "PAN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Papua New Guinea"),
                      Name = "Papua New Guinea",
                      CountryCode = "PNG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Paraguay"),
                      Name = "Paraguay",
                      CountryCode = "PAR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Peru"),
                      Name = "Peru",
                      CountryCode = "PER"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Philippines"),
                      Name = "Philippines",
                      CountryCode = "PHI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Poland"),
                      Name = "Poland",
                      CountryCode = "POL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Portugal"),
                      Name = "Portugal",
                      CountryCode = "POR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Qatar"),
                      Name = "Qatar",
                      CountryCode = "QAT"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Romania"),
                      Name = "Romania",
                      CountryCode = "ROU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Russia"),
                      Name = "Russia",
                      CountryCode = "RUS"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Rwanda"),
                      Name = "Rwanda",
                      CountryCode = "RWA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Saint Kitts and Nevis"),
                      Name = "Saint Kitts and Nevis",
                      CountryCode = "SKN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Saint Lucia"),
                      Name = "Saint Lucia",
                      CountryCode = "LCA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Saint Vincent and the Grenadines"),
                      Name = "Saint Vincent and the Grenadines",
                      CountryCode = "VIN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Samoa"),
                      Name = "Samoa",
                      CountryCode = "SAM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_San Marino"),
                      Name = "San Marino",
                      CountryCode = "SMR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Sao Tome and Principe"),
                      Name = "Sao Tome and Principe",
                      CountryCode = "STP"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Saudi Arabia"),
                      Name = "Saudi Arabia",
                      CountryCode = "KSA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Senegal"),
                      Name = "Senegal",
                      CountryCode = "SEN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Serbia"),
                      Name = "Serbia",
                      CountryCode = "SRB"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Seychelles"),
                      Name = "Seychelles",
                      CountryCode = "SEY"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Sierra Leone"),
                      Name = "Sierra Leone",
                      CountryCode = "SLE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Singapore"),
                      Name = "Singapore",
                      CountryCode = "SGP"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Slovakia"),
                      Name = "Slovakia",
                      CountryCode = "SVK"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Slovenia"),
                      Name = "Slovenia",
                      CountryCode = "SLO"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Solomon Islands"),
                      Name = "Solomon Islands",
                      CountryCode = "SOL"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Somalia"),
                      Name = "Somalia",
                      CountryCode = "SOM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_South Africa"),
                      Name = "South Africa",
                      CountryCode = "RSA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_South Korea"),
                      Name = "South Korea",
                      CountryCode = "KOR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_South Sudan"),
                      Name = "South Sudan",
                      CountryCode = "SSD"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Spain"),
                      Name = "Spain",
                      CountryCode = "ESP"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Sri Lanka"),
                      Name = "Sri Lanka",
                      CountryCode = "SRI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Sudan"),
                      Name = "Sudan",
                      CountryCode = "SUD"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Suriname"),
                      Name = "Suriname",
                      CountryCode = "SUR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("Country_Sweden"),
                      Name = "Sweden",
                      CountryCode = "SWE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create(   "Country_Switzerland"),
                      Name = "Switzerland",
                      CountryCode = "SUI"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create(  "Country_Syria"),
                      Name = "Syria",
                      CountryCode = "SYR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create    (   "Country_Tajikistan"),
                      Name = "Tajikistan",
                      CountryCode = "TJK"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Tanzania"),
                      Name = "Tanzania",
                      CountryCode = "TAN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Thailand"),
                      Name = "Thailand",
                      CountryCode = "THA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create( "Country_Timor-Leste"),
                      Name = "Timor-Leste",
                      CountryCode = "TLS"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create( "Country_Togo"),
                      Name = "Togo",
                      CountryCode = "TOG"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create(  "Country_Tonga"),
                      Name = "Tonga",
                      CountryCode = "TGA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create("  Country_     Trinidad     and     Tobago"),
                      Name = "Trinidad and Tobago",
                      CountryCode = "TTO"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Tunisia"),
                      Name = "Tunisia",
                      CountryCode = "TUN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Turkey"),
                      Name = "Turkey",
                      CountryCode = "TUR"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create    (   "Country_Turkmenistan"),
                      Name = "Turkmenistan",
                      CountryCode = "TKM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Tuvalu"),
                      Name = "Tuvalu",
                      CountryCode = "TUV"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Uganda"),
                      Name = "Uganda",
                      CountryCode = "UGA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Ukraine"),
                      Name = "Ukraine",
                      CountryCode = "UKR"
                  },
                  new Country
                  {
                     Id = DeterministicGuid.Create( "Country_United Arab Emirates"),
                     Name = "United Arab Emirates",
                     CountryCode = "UAE"
                  },
                  new Country
                  {
                     Id = DeterministicGuid.Create( "Country_United Kingdom"),
                     Name = "United Kingdom",
                     CountryCode = "GBR"
                  },
                  new Country
                  {
                     Id = DeterministicGuid.Create( "Country_United States of America"),
                     Name = "United States of America",
                     CountryCode = "USA"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Uruguay"),
                      Name = "Uruguay",
                      CountryCode = "URU"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create    (   "Country_Uzbekistan"),
                      Name = "Uzbekistan",
                      CountryCode = "UZB"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Vanuatu"),
                      Name = "Vanuatu",
                      CountryCode = "VAN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Venezuela"),
                      Name = "Venezuela",
                      CountryCode = "VEN"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create (   "Country_Vietnam"),
                      Name = "Vietnam",
                      CountryCode = "VIE"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create ( "Country_Yemen"),
                      Name = "Yemen",
                      CountryCode = "YEM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create(    "Country_Zambia"),
                      Name = "Zambia",
                      CountryCode = "ZAM"
                  },
                  new Country
                  {
                      Id = DeterministicGuid.Create(    "Country_Zimbabwe"),
                      Name = "Zimbabwe",
                      CountryCode = "ZIM"
                  }
         };
    }
}