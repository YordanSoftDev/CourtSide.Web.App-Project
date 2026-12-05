using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourtSide.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnCountryCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4ddf884a-e7a4-ba46-31a9-fa1c7b44500c"));

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                table: "Countries",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("02cd4e92-696f-f50f-440d-ae6fa114a8ec"),
                column: "CountryCode",
                value: "MLI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("02df6b28-fd03-7218-5910-8b859caf1e90"),
                column: "CountryCode",
                value: "BEN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("030a4b3c-9650-a761-143c-b5d512416450"),
                column: "CountryCode",
                value: "TUR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("034b0186-da17-fa28-0816-c47b7766fba0"),
                column: "CountryCode",
                value: "GHA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("0401f956-fea7-4ed0-18bf-33d642094729"),
                column: "CountryCode",
                value: "ERI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("0411d57e-64c2-95ce-1b39-ae218af18ee1"),
                column: "CountryCode",
                value: "VIN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("04ede756-d514-696e-2456-039c4837c19a"),
                column: "CountryCode",
                value: "KSA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("0632e4f3-f45f-1685-c723-b5debab46ad7"),
                column: "CountryCode",
                value: "LAO");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("063b7b24-142f-988a-d408-cedbf3739f9b"),
                column: "CountryCode",
                value: "TLS");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("09678de0-a810-11e4-8792-4914194808ec"),
                column: "CountryCode",
                value: "CHI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("1265c601-0d79-510b-f5c2-dca5d6db2050"),
                column: "CountryCode",
                value: "CZE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("1335982f-2af1-4bd9-856b-4b254b85c23b"),
                column: "CountryCode",
                value: "BAN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("133ed024-88c6-251c-6207-e2469cd1b5b9"),
                column: "CountryCode",
                value: "FRA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("1384d758-5c6b-a7ca-7500-098a5121ecf4"),
                column: "CountryCode",
                value: "KUW");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("185127cd-c953-e57d-3c8e-21bc517e67a6"),
                column: "CountryCode",
                value: "CHN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("1a9916b5-bac9-69ae-5196-7a5988152168"),
                column: "CountryCode",
                value: "CHA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("1f7fdc55-7cab-9257-e3a2-237f741da4b4"),
                column: "CountryCode",
                value: "ISR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2910aa10-3829-16a5-cd30-d6eef830df08"),
                column: "CountryCode",
                value: "FSM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2a8a5ae7-2982-bc62-86fb-772d5d215cea"),
                column: "CountryCode",
                value: "SEY");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2a933e76-a10e-0e19-a673-9c8ec0fc3e6b"),
                column: "CountryCode",
                value: "PAN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2b615fa4-84c2-8bfb-8031-502bf5f022c9"),
                column: "CountryCode",
                value: "LBR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2c6571f7-3e09-9af1-18f1-007fc6a09ba1"),
                column: "CountryCode",
                value: "SOM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2cade91f-16fb-f944-82a9-843628e94e32"),
                column: "CountryCode",
                value: "ANG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2eca314d-8e01-a89b-dc72-9ce4b37901ed"),
                column: "CountryCode",
                value: "CYP");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2f775571-d309-3996-349c-9e8b256f89e5"),
                column: "CountryCode",
                value: "SSD");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("2ffc56a1-8b48-2058-c5ba-73b476366843"),
                column: "CountryCode",
                value: "CIV");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("31065125-4a0a-8226-7ef4-373d232909bb"),
                column: "CountryCode",
                value: "NEP");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("324f36ac-a157-0376-cabf-749cb21f8da4"),
                column: "CountryCode",
                value: "TKM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3303b1e1-a815-51fb-de5e-44ca510e189c"),
                column: "CountryCode",
                value: "SVK");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3321bad3-eec7-c712-6875-64f821ea4f46"),
                column: "CountryCode",
                value: "VAN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3354ec5b-2e6c-f880-75fd-d27587980c58"),
                column: "CountryCode",
                value: "NOR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("35543cc1-56e7-9fa1-ba20-73e9cd5bec7c"),
                column: "CountryCode",
                value: "ZAM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("35898a8e-1f4e-9909-16e4-f19eeb20f6af"),
                column: "CountryCode",
                value: "MOZ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("35c84cb1-05db-6c27-1195-046233e13be5"),
                column: "CountryCode",
                value: "RWA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("37e511fc-60d5-4a3b-74bd-9b9b007a97fb"),
                column: "CountryCode",
                value: "ARG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3821c37b-f4b1-6cf1-ea0c-2d2d44e25600"),
                column: "CountryCode",
                value: "ECU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("38cb61dd-3fb5-4481-fa07-bcc7d36f5690"),
                column: "CountryCode",
                value: "AUS");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("39eeac90-06ea-1fbd-0f45-1dfb5027d658"),
                column: "CountryCode",
                value: "KEN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3b497f86-4e54-0171-a87b-29f3324f5bdf"),
                column: "CountryCode",
                value: "NIG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3b96c728-d343-f8d6-fda5-fc05c21618a7"),
                column: "CountryCode",
                value: "TUV");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3d0073dc-3b6a-2d44-2e74-7df2aa676d9d"),
                column: "CountryCode",
                value: "PRK");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("3d1ce2f9-ba43-9525-4b48-afcd896bb7a4"),
                column: "CountryCode",
                value: "PNG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4050e978-8fd3-368f-aca1-4248e366b6b3"),
                column: "CountryCode",
                value: "ETH");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("434d62d9-6339-89ee-0fa2-ba0385c98b47"),
                column: "CountryCode",
                value: "BRU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("437fc064-51ca-048f-27d3-895df2f365ba"),
                column: "CountryCode",
                value: "SWE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("494bd034-9519-44a4-05af-41eadce5dc4b"),
                column: "CountryCode",
                value: "LBN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("49b0e9c5-b060-55d4-7164-e4c538850f92"),
                column: "CountryCode",
                value: "DJI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4a392f39-ce99-6c69-5984-6d018b8c0150"),
                column: "CountryCode",
                value: "GEO");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4bc477ac-cee6-ec99-602e-47327725bd93"),
                column: "CountryCode",
                value: "BAH");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4c4eec64-a1d4-3de1-2177-139fdc6e755b"),
                column: "CountryCode",
                value: "URU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4c948dae-5b45-5037-ba9c-977cceab6750"),
                column: "CountryCode",
                value: "EGY");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4decd5d6-b64c-9f4d-185b-d4443500a732"),
                column: "CountryCode",
                value: "BRA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("4ecc0b9c-72b3-0ac4-6334-9d63e698bf08"),
                column: "CountryCode",
                value: "PAR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("50d77856-509b-5356-b628-39b9524c8e86"),
                column: "CountryCode",
                value: "OMA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("52eb80a6-ca53-b044-5291-dd534aafcb5e"),
                column: "CountryCode",
                value: "GUY");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("52fff4c8-4a02-8cff-0161-900bc34e7cc6"),
                column: "CountryCode",
                value: "NRU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("53fa4969-ca32-0bd3-303b-a9db2ac86f1c"),
                column: "CountryCode",
                value: "INA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("556da8cb-da33-7a7d-d668-fa6ab0aeff6f"),
                column: "CountryCode",
                value: "SWZ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("55df2aa9-83f5-b024-1ec1-5f8a2df9e24b"),
                column: "CountryCode",
                value: "BLR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("5742bbcf-4458-5b41-346c-a0aceb814e8e"),
                column: "CountryCode",
                value: "SEN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("58d2cb88-d692-5b52-0c35-7cd3bb67819b"),
                column: "CountryCode",
                value: "NCA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("5a76cb54-3ce5-28b9-cc2a-3435a71f94b6"),
                column: "CountryCode",
                value: "DOM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("5d5e3c89-2beb-f2bd-7773-ce812f45bebe"),
                column: "CountryCode",
                value: "ITA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("5d9503e5-da9b-1b6f-af16-394b2310e4e4"),
                column: "CountryCode",
                value: "VAT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("5f096f4b-8929-65de-fd36-db7558756437"),
                column: "CountryCode",
                value: "GER");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6165486d-2371-1510-d806-5d17165991c1"),
                column: "CountryCode",
                value: "DMA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("628eeefb-2a3b-3132-2e0e-d39460edff05"),
                column: "CountryCode",
                value: "VIE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("62ea4034-bfd0-6f91-38a6-1cb072981e99"),
                column: "CountryCode",
                value: "JOR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("63e8301a-102e-9527-651a-fafe14c50951"),
                column: "CountryCode",
                value: "ARM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("66ea5e96-896d-65e8-d2c2-30c67de53fed"),
                column: "CountryCode",
                value: "COM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("67282f7d-7a53-e707-ebe7-8448cb23d1d3"),
                column: "CountryCode",
                value: "GUI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("67aaa934-331b-91ed-5fa4-12e9a6e71580"),
                column: "CountryCode",
                value: "LTU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("699d495d-5f2d-2922-c8ae-049043d4f326"),
                column: "CountryCode",
                value: "BOL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6b08eedc-910d-78a4-1686-74bbe3428f53"),
                column: "CountryCode",
                value: "COD");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6bceeccd-1374-fd7f-d91c-e60a093e07b6"),
                column: "CountryCode",
                value: "MDV");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6ccc4ce4-a354-3827-6ac4-81d0d122edf1"),
                column: "CountryCode",
                value: "SUD");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6cd49520-ad18-21af-4b07-3b15a7626b1d"),
                column: "CountryCode",
                value: "ESP");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6de17520-fdb8-b123-69e6-bf17f4613dde"),
                column: "CountryCode",
                value: "SMR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6e1c0409-a38d-8f5d-07ed-e83fd9839bfc"),
                column: "CountryCode",
                value: "BIZ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("6e20db1b-a1ea-86e5-8ed2-59eb01b8f091"),
                column: "CountryCode",
                value: "UZB");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("701743a7-417e-25c2-a18a-42cfa7f82daf"),
                column: "CountryCode",
                value: "NGR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("708d839c-0311-0f27-23a6-f9b22cf9008e"),
                column: "CountryCode",
                value: "SUR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("71304549-dfa2-acec-aa49-2be5657ce2ab"),
                column: "CountryCode",
                value: "BUL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("717a1e86-e443-a658-a307-a399e8988dfe"),
                column: "CountryCode",
                value: "MON");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("719c2faf-0605-0d8a-be2c-2ed2512b702d"),
                column: "CountryCode",
                value: "MAS");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("71dd9f8e-0ac6-8873-e309-4710e48eeaef"),
                column: "CountryCode",
                value: "KAZ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("72a09b33-a328-a5a7-ca35-5bad85778db8"),
                column: "CountryCode",
                value: "YEM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("72a8812b-e88c-c3b6-53c2-41dfc273ee55"),
                column: "CountryCode",
                value: "IND");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("75324c44-0aa6-2886-23fc-b5b13c330752"),
                column: "CountryCode",
                value: "IRI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("75e947b9-1db1-1d25-0590-373f18b725b0"),
                column: "CountryCode",
                value: "ALB");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("772b17c4-210d-90dc-1635-aae9eb34f502"),
                column: "CountryCode",
                value: "MTN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7750521e-3be7-187f-df2d-e49ef7e9f275"),
                column: "CountryCode",
                value: "GAB");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("793d6e08-4b5c-1895-d2cf-b3308e19d18e"),
                column: "CountryCode",
                value: "EST");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7ac27870-70b7-f619-6b7d-fe3fce0119ab"),
                column: "CountryCode",
                value: "SYR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7b6e13f1-4041-fc30-0f0c-f9c59ed8cdf4"),
                column: "CountryCode",
                value: "AND");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7bb5dc85-2541-0a8b-06fc-3be7deb8094f"),
                column: "CountryCode",
                value: "AFG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7cd806df-4622-802c-1e6f-5ebbbd58762d"),
                column: "CountryCode",
                value: "RUS");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7e0578f9-12b8-f138-186a-f2043065af01"),
                column: "CountryCode",
                value: "CPV");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7ef8ac46-0670-9893-1b52-a6d2ecf85a62"),
                column: "CountryCode",
                value: "MYA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("7f20a7cc-0aaa-8c85-ee73-b397ed591ef2"),
                column: "CountryCode",
                value: "BUR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("81549952-2be2-313f-9117-f276a18ecbcc"),
                column: "CountryCode",
                value: "GBS");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8179a68f-5711-7b1d-e014-89084ebbb6f3"),
                column: "CountryCode",
                value: "HAI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("822b319e-4b4b-a5c1-b0b1-44025fc1f6c7"),
                column: "CountryCode",
                value: "AZE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("831e03bc-bdbc-0c48-ab88-8c05bd154435"),
                column: "CountryCode",
                value: "BHU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("83410ea0-5e0a-76b5-0e4a-bdba5e182585"),
                column: "CountryCode",
                value: "SOL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("83d3faf7-290a-0aa5-ab53-002c56c7fa43"),
                column: "CountryCode",
                value: "PLE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("85030daa-b187-20ac-4b97-81ba33adc5bf"),
                column: "CountryCode",
                value: "KOR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8509ac11-f3f9-c65f-538d-466aafce2e26"),
                column: "CountryCode",
                value: "GEQ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8742629d-e1ea-1c3d-5d35-d2886a2978a6"),
                column: "CountryCode",
                value: "PAK");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("874f6fde-5b5f-3c5a-4b2c-fa72dca72450"),
                column: "CountryCode",
                value: "ESA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8766a659-d8b0-fef0-83d0-7915341a771d"),
                column: "CountryCode",
                value: "TGA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("89eef427-e7b0-1434-1c39-ad90877fdd4a"),
                column: "CountryCode",
                value: "MKD");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("89fa8d38-0138-e506-b39d-9c30a8a73146"),
                column: "CountryCode",
                value: "NED");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8b714b91-782f-d2d8-12ea-b047ab58ed4e"),
                column: "CountryCode",
                value: "STP");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8c0d9600-f3cb-6701-02c1-f7d3e2e33751"),
                column: "CountryCode",
                value: "MAW");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8c72bb01-f139-1b8e-d31f-2520d9c63b98"),
                column: "CountryCode",
                value: "CAN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8d4a5241-680c-c361-7e7e-0078f4804705"),
                column: "CountryCode",
                value: "IRL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("8e87e6e7-b38d-7ed7-2b47-fab7d15b0bef"),
                column: "CountryCode",
                value: "PER");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("93055199-47cf-3e0a-2bd8-c126ece743bd"),
                column: "CountryCode",
                value: "ISL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("96ae7aa1-92fa-1163-7479-1fb2727ee71c"),
                column: "CountryCode",
                value: "SKN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("96aed746-f45c-05ca-f53c-19abaef7b281"),
                column: "CountryCode",
                value: "SLO");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("97515b37-c2fa-6b91-b3b4-df07b815bdc0"),
                column: "CountryCode",
                value: "FIJ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("97c3ccff-1cca-e766-97c4-b7e8e7f9f1c6"),
                column: "CountryCode",
                value: "MLT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("994884f9-51f3-591d-be60-502cc7abef2c"),
                column: "CountryCode",
                value: "LUX");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("99e87dfb-f2ea-12dc-0b5b-ccc99712a908"),
                column: "CountryCode",
                value: "LBA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a071c251-edb4-8085-fcd6-3dc6ecb08dad"),
                column: "CountryCode",
                value: "ALG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a07e8fbb-e337-1765-6b98-62fc46244a7a"),
                column: "CountryCode",
                value: "BEL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a1d65bf8-02d6-df04-ce84-9b614353f054"),
                column: "CountryCode",
                value: "COL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a30fb6a1-48da-8efc-1cfa-c70cf1c30d1d"),
                column: "CountryCode",
                value: "CAM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a4b706d4-f2b0-d6c1-827e-36163f74cb39"),
                column: "CountryCode",
                value: "ANT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a5a94fd0-3af9-a186-fbde-1ba8c50f141c"),
                column: "CountryCode",
                value: "ROU");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("a9652dc0-ac92-433b-dd92-d6598149823b"),
                column: "CountryCode",
                value: "MEX");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("aaa12cd3-4b12-d434-874e-d5ee1f99397a"),
                column: "CountryCode",
                value: "AUT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ab149043-0197-42f8-21fc-8d82d569650f"),
                column: "CountryCode",
                value: "MGL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("abcfdd20-fa0d-06da-8097-d34273efc7b3"),
                column: "CountryCode",
                value: "UKR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ac05715a-891e-88df-93cf-93012a398933"),
                column: "CountryCode",
                value: "POL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("acacea66-2429-4a8a-1ff6-c21ebd65d5ce"),
                column: "CountryCode",
                value: "CUB");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ad04f235-a5b4-84ef-fea5-0c81750d6db8"),
                column: "CountryCode",
                value: "GRE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("adb0fd75-1c43-25c7-ef84-1949b9a27392"),
                column: "CountryCode",
                value: "NAM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("aeb3e1f0-0cc4-8dcd-db4d-626e1da8d798"),
                column: "CountryCode",
                value: "POR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("aeee815e-f648-88b2-cb54-93e6c9921b10"),
                column: "CountryCode",
                value: "DEN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("afaf367c-a6f8-8062-58ce-a267ea019eb0"),
                column: "CountryCode",
                value: "KGZ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b011104c-0e25-9420-322f-40eed30b96d5"),
                column: "CountryCode",
                value: "PHI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b17223a3-ff40-8c56-3136-e4c95b187f48"),
                column: "CountryCode",
                value: "SUI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b17547c4-388b-c4d0-b04e-0c68f237e2be"),
                column: "CountryCode",
                value: "CAF");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b344a091-8586-4111-74d9-b8ee079eaa02"),
                column: "CountryCode",
                value: "BRN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b7e3cb8a-6042-6b4c-e78f-23e9abfeff50"),
                column: "CountryCode",
                value: "LIE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b9168f16-9d17-a908-28f8-727ccafbf3ad"),
                column: "CountryCode",
                value: "LES");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("b98c2b1b-82d0-15d4-3ec1-5adac5f856e3"),
                column: "CountryCode",
                value: "SRB");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ba6dff51-56d1-3943-e5c9-0985e561a870"),
                column: "CountryCode",
                value: "QAT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("bc9618b2-5e31-be53-774d-31d580708859"),
                column: "CountryCode",
                value: "LAT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("bcd8f34e-cf9e-0e27-2634-f9fd7641e75d"),
                column: "CountryCode",
                value: "KIR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("bf0fbb61-7cc0-0ea6-d8dc-4985981cbd28"),
                column: "CountryCode",
                value: "BDI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("c4eb5bb0-97a8-b3c1-14bf-02dba2fb1893"),
                column: "CountryCode",
                value: "FIN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("caf7e0b6-cb80-d36a-ef40-08edad595cba"),
                column: "CountryCode",
                value: "MRI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ce3470d1-42f0-ce8c-0137-c272d95ad33e"),
                column: "CountryCode",
                value: "JAM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ce9470a0-8342-648d-cc6f-78d2fcdb58c9"),
                column: "CountryCode",
                value: "TJK");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("cf861546-ceeb-93d7-905f-c081eed2dd91"),
                column: "CountryCode",
                value: "NZL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("d0972e9a-d72a-78dd-13b8-7b1f37891963"),
                column: "CountryCode",
                value: "UGA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("d3ff130b-5386-50ad-568a-09890b9fa9b9"),
                column: "CountryCode",
                value: "HUN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("d5ff4132-0bb3-897e-5d6c-2a327e79afcf"),
                column: "CountryCode",
                value: "GAM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("d72a2a0d-83b6-d441-c40e-e82e8d57b836"),
                column: "CountryCode",
                value: "MHL");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("d8b5b059-d695-e610-ed34-8f73116b6a19"),
                column: "CountryCode",
                value: "MNE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("d9d45239-54ae-585f-d8a9-65188bbd7fe2"),
                column: "CountryCode",
                value: "UAE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("da8012e8-6afc-9ec5-9067-3792c8f835c0"),
                column: "CountryCode",
                value: "LCA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("dd30551f-0c7e-6316-c248-eef7d50ba4d7"),
                column: "CountryCode",
                value: "MDA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("df9949c3-ebf0-1960-9031-a61ed220417b"),
                column: "CountryCode",
                value: "MAR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("dfd7c9b0-2e1a-4d30-d08f-a7d46b87e891"),
                column: "CountryCode",
                value: "CRC");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e14ff148-8ede-1b4a-8ffc-c618d8a0d837"),
                column: "CountryCode",
                value: "SGP");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e18409f3-13cd-03c8-d2ab-5b4a30b93ad8"),
                column: "CountryCode",
                value: "SAM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e20b2069-d8fe-ec08-f16e-dc2fae4e6b20"),
                column: "CountryCode",
                value: "GBR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e4f6c47a-df7f-3784-3885-86f86b36c656"),
                column: "CountryCode",
                value: "VEN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e582efa0-f448-9b8e-81ec-140e0759401b"),
                column: "CountryCode",
                value: "TUN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e5948bc3-6513-2bab-7f42-e6ce69e45199"),
                column: "CountryCode",
                value: "USA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e5ede489-8b0a-518b-b299-342d9fd2eb28"),
                column: "CountryCode",
                value: "TOG");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e6bfe824-d7f7-f321-3c8f-99b823479846"),
                column: "CountryCode",
                value: "TAN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e79c95e9-66f7-7cb1-2d14-8ddfeaab185e"),
                column: "CountryCode",
                value: "MAD");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e7a30774-eb95-2f4f-9ee7-dfe166205c6a"),
                column: "CountryCode",
                value: "SLE");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e898f629-48c8-5ba8-89ac-8079b4814377"),
                column: "CountryCode",
                value: "GUA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("e9c32735-2cab-4595-25af-8ead9b5ccf77"),
                column: "CountryCode",
                value: "BIH");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ebcd6139-e0f8-9c8a-173c-16a54e1d12cf"),
                column: "CountryCode",
                value: "BAR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ec81362f-cda4-033b-ab0b-e27d95a3903f"),
                column: "CountryCode",
                value: "RSA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ee0d57c9-f60c-b24e-1be2-a76aa645bc22"),
                column: "CountryCode",
                value: "THA");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("f04d4af9-891d-81e4-842e-950d11d8a76f"),
                column: "CountryCode",
                value: "ZIM");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("f09b59c7-ff23-1589-0ce5-ba9e9bccbadc"),
                column: "CountryCode",
                value: "CGO");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("f10c1873-805a-8efd-4570-4e3acd4bb54a"),
                column: "CountryCode",
                value: "JPN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("f37c8a86-531a-aee7-258c-b49ff571e93f"),
                column: "CountryCode",
                value: "CMR");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("f53ac03d-f424-20e0-d3ac-50592c435647"),
                column: "CountryCode",
                value: "PLW");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("f99aba81-e494-8111-59b1-b8149a9094bd"),
                column: "CountryCode",
                value: "GRN");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("fab102bf-b5f1-1dc9-77c8-88a8f25ec011"),
                column: "CountryCode",
                value: "BOT");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("fafe6ec9-732a-44f2-e128-cf590e7bd447"),
                column: "CountryCode",
                value: "CRO");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("fc0b2577-3c07-68f2-5ad4-e22a59816df4"),
                column: "CountryCode",
                value: "IRQ");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("fc398a93-e156-321d-7e2f-0171692a70bb"),
                column: "CountryCode",
                value: "SRI");

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("ff1a7a06-47dd-96e8-c309-0024bacaea03"),
                column: "CountryCode",
                value: "HON");

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "CountryCode", "IsDeleted", "Name" },
                values: new object[] { new Guid("fc7266ec-8d99-a9ba-ae48-a9d214558e75"), "TTO", false, "Trinidad and Tobago" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: new Guid("fc7266ec-8d99-a9ba-ae48-a9d214558e75"));

            migrationBuilder.DropColumn(
                name: "CountryCode",
                table: "Countries");

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "IsDeleted", "Name" },
                values: new object[] { new Guid("4ddf884a-e7a4-ba46-31a9-fa1c7b44500c"), false, "Trinidad and Tobago" });
        }
    }
}
