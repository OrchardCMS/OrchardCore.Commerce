using OrchardCore.Commerce.MoneyDataType.Abstractions;
using OrchardCore.Commerce.MoneyDataType.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace OrchardCore.Commerce.MoneyDataType;

public readonly partial struct Currency
{
    private static readonly CurrencyProvider _defaultProvider;

    [SuppressMessage(
        "Usage",
        "CA2207:Initialize value type static fields inline",
        Justification = $"Necessary to ensure that the {nameof(_defaultProvider)} field is initialized first.")]
    static Currency() => _defaultProvider = new();

    public static ICurrency UnspecifiedCurrency { get; } = new Currency("Unspecified", "Unspecified", "---", "---");

    // This is a special case (rendered with specific formatting with invariant culture) due to the currency's
    // international nature. The values provided come from the RegionInfo of "en-EU" as available on Windows or Linux.
    // It's hard coded because this culture/region is not available on all platforms.
    public static ICurrency Euro { get; } = new Currency("European Union", "European Union", "€", "EUR");

    public static ICurrency UnitedArabEmiratesDirham => GetCurrency("AED");
    public static ICurrency AfghanAfghani => GetCurrency("AFN");
    public static ICurrency AlbanianLek => GetCurrency("ALL");
    public static ICurrency ArmenianDram => GetCurrency("AMD");
    public static ICurrency ArgentinePeso => GetCurrency("ARS");
    public static ICurrency AustralianDollar => GetCurrency("AUD");
    public static ICurrency AzerbaijaniManat => GetCurrency("AZN");
    public static ICurrency BosniaHerzegovinaConvertibleMark => GetCurrency("BAM");
    public static ICurrency BangladeshiTaka => GetCurrency("BDT");
    public static ICurrency BulgarianLev => GetCurrency("BGN");
    public static ICurrency BahrainiDinar => GetCurrency("BHD");
    public static ICurrency BruneiDollar => GetCurrency("BND");
    public static ICurrency BolivianBoliviano => GetCurrency("BOB");
    public static ICurrency BrazilianReal => GetCurrency("BRL");
    public static ICurrency BitCoin => GetCurrency("BTC");
    public static ICurrency BhutaneseNgultrum => GetCurrency("BTN");
    public static ICurrency BotswananPula => GetCurrency("BWP");
    public static ICurrency BelarusianRuble => GetCurrency("BYN");
    public static ICurrency BelizeDollar => GetCurrency("BZD");
    public static ICurrency CanadianDollar => GetCurrency("CAD");
    public static ICurrency CongoleseFranc => GetCurrency("CDF");
    public static ICurrency SwissFranc => GetCurrency("CHF");
    public static ICurrency ChileanPeso => GetCurrency("CLP");
    public static ICurrency ChineseYuan => GetCurrency("CNY");
    public static ICurrency ColombianPeso => GetCurrency("COP");
    public static ICurrency CostaRicanColón => GetCurrency("CRC");
    public static ICurrency CubanPeso => GetCurrency("CUP");
    public static ICurrency CzechKoruna => GetCurrency("CZK");
    public static ICurrency DanishKrone => GetCurrency("DKK");
    public static ICurrency DominicanPeso => GetCurrency("DOP");
    public static ICurrency AlgerianDinar => GetCurrency("DZD");
    public static ICurrency EgyptianPound => GetCurrency("EGP");
    public static ICurrency EritreanNakfa => GetCurrency("ERN");
    public static ICurrency EthiopianBirr => GetCurrency("ETB");
    public static ICurrency BritishPound => GetCurrency("GBP");
    public static ICurrency GeorgianLari => GetCurrency("GEL");
    public static ICurrency GuatemalanQuetzal => GetCurrency("GTQ");
    public static ICurrency HongKongDollar => GetCurrency("HKD");
    public static ICurrency HonduranLempira => GetCurrency("HNL");
    public static ICurrency CroatianKuna => GetCurrency("HRK");
    public static ICurrency HaitianGourde => GetCurrency("HTG");
    public static ICurrency HungarianForint => GetCurrency("HUF");
    public static ICurrency IndonesianRupiah => GetCurrency("IDR");
    public static ICurrency IsraeliNewShekel => GetCurrency("ILS");
    public static ICurrency IndianRupee => GetCurrency("INR");
    public static ICurrency IraqiDinar => GetCurrency("IQD");
    public static ICurrency IranianRial => GetCurrency("IRR");
    public static ICurrency IcelandicKróna => GetCurrency("ISK");
    public static ICurrency JamaicanDollar => GetCurrency("JMD");
    public static ICurrency JordanianDinar => GetCurrency("JOD");
    public static ICurrency JapaneseYen => GetCurrency("JPY");
    public static ICurrency KenyanShilling => GetCurrency("KES");
    public static ICurrency KyrgystaniSom => GetCurrency("KGS");
    public static ICurrency CambodianRiel => GetCurrency("KHR");
    public static ICurrency SouthKoreanWon => GetCurrency("KRW");
    public static ICurrency KuwaitiDinar => GetCurrency("KWD");
    public static ICurrency KazakhstaniTenge => GetCurrency("KZT");
    public static ICurrency LaotianKip => GetCurrency("LAK");
    public static ICurrency LebanesePound => GetCurrency("LBP");
    public static ICurrency SriLankanRupee => GetCurrency("LKR");
    public static ICurrency LibyanDinar => GetCurrency("LYD");
    public static ICurrency MoroccanDirham => GetCurrency("MAD");
    public static ICurrency MoldovanLeu => GetCurrency("MDL");
    public static ICurrency MacedonianDenar => GetCurrency("MKD");
    public static ICurrency MyanmarKyat => GetCurrency("MMK");
    public static ICurrency MongolianTugrik => GetCurrency("MNT");
    public static ICurrency MacanesePataca => GetCurrency("MOP");
    public static ICurrency MaldivianRufiyaa => GetCurrency("MVR");
    public static ICurrency MexicanPeso => GetCurrency("MXN");
    public static ICurrency MalaysianRinggit => GetCurrency("MYR");
    public static ICurrency NigerianNaira => GetCurrency("NGN");
    public static ICurrency NicaraguanCórdoba => GetCurrency("NIO");
    public static ICurrency NorwegianKrone => GetCurrency("NOK");
    public static ICurrency NepaleseRupee => GetCurrency("NPR");
    public static ICurrency NewZealandDollar => GetCurrency("NZD");
    public static ICurrency OmaniRial => GetCurrency("OMR");
    public static ICurrency PanamanianBalboa => GetCurrency("PAB");
    public static ICurrency PeruvianSol => GetCurrency("PEN");
    public static ICurrency PhilippinePiso => GetCurrency("PHP");
    public static ICurrency PakistaniRupee => GetCurrency("PKR");
    public static ICurrency PolishZloty => GetCurrency("PLN");
    public static ICurrency ParaguayanGuarani => GetCurrency("PYG");
    public static ICurrency QatariRial => GetCurrency("QAR");
    public static ICurrency RomanianLeu => GetCurrency("RON");
    public static ICurrency SerbianDinar => GetCurrency("RSD");
    public static ICurrency RussianRuble => GetCurrency("RUB");
    public static ICurrency RwandanFranc => GetCurrency("RWF");
    public static ICurrency SaudiRiyal => GetCurrency("SAR");
    public static ICurrency SwedishKrona => GetCurrency("SEK");
    public static ICurrency SingaporeDollar => GetCurrency("SGD");
    public static ICurrency SomaliShilling => GetCurrency("SOS");
    public static ICurrency SyrianPound => GetCurrency("SYP");
    public static ICurrency ThaiBaht => GetCurrency("THB");
    public static ICurrency TajikistaniSomoni => GetCurrency("TJS");
    public static ICurrency TurkmenistaniManat => GetCurrency("TMT");
    public static ICurrency TunisianDinar => GetCurrency("TND");
    public static ICurrency TurkishLira => GetCurrency("TRY");
    public static ICurrency TrinidadAndTobagoDollar => GetCurrency("TTD");
    public static ICurrency NewTaiwanDollar => GetCurrency("TWD");
    public static ICurrency UgandanShilling => GetCurrency("UGX");
    public static ICurrency UkrainianHryvnia => GetCurrency("UAH");
    public static ICurrency UsDollar => GetCurrency("USD");
    public static ICurrency UruguayanPeso => GetCurrency("UYU");
    public static ICurrency UzbekistaniSom => GetCurrency("UZS");
    public static ICurrency VenezuelanBolívar => GetCurrency("VES");
    public static ICurrency VietnameseDong => GetCurrency("VND");
    public static ICurrency CentralAfricanCfaFranc => GetCurrency("XAF");
    public static ICurrency EastCaribbeanDollar => GetCurrency("XCD");
    public static ICurrency SpecialDrawingRights => GetCurrency("XDR");
    public static ICurrency WestAfricanCfaFranc => GetCurrency("XOF");
    public static ICurrency YemeniRial => GetCurrency("YER");
    public static ICurrency SouthAfricanRand => GetCurrency("ZAR");

    public static ICurrency? GetByIsoCode(string? isoCode) => _defaultProvider.GetCurrency(isoCode);

    public static bool IsKnownCurrency(string? isoCode) => _defaultProvider.IsKnownCurrency(isoCode);

    public static ICurrency? FromIsoCode(string? code, IEnumerable<ICurrencyProvider>? providers = null) =>
        _defaultProvider.GetCurrency(code) ??
        providers?.GetFirstCurrency(currency => currency.CurrencyIsoCode == code);

    public static ICurrency? FromNativeName(string name, IEnumerable<ICurrencyProvider>? providers = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Must provide a name.", nameof(name));
        }

        return providers?.GetFirstCurrency(currency => currency.NativeName == name);
    }

    public static ICurrency? FromEnglishName(string name, IEnumerable<ICurrencyProvider>? providers = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Must provide a name.", nameof(name));
        }

        return providers?.GetFirstCurrency(currency => currency.EnglishName == name);
    }

    public static ICurrency? FromRegion(RegionInfo region, IEnumerable<ICurrencyProvider>? providers = null)
    {
        ArgumentNullException.ThrowIfNull(region);

        return _defaultProvider.GetCurrency(region.ISOCurrencySymbol) ??
               FromIsoCode(region.ISOCurrencySymbol, providers);
    }

    public static ICurrency FromCulture(CultureInfo? culture, IEnumerable<ICurrencyProvider>? providers = null) =>
        FromIsoCurrencyCode(culture?.TryGetRegionInfo()?.ISOCurrencySymbol, providers);

    public static ICurrency FromIsoCurrencyCode(string? isoCode, IEnumerable<ICurrencyProvider>? providers = null)
    {
        switch (isoCode)
        {
            case null: return UnspecifiedCurrency;
            case "EUR": return Euro;
            default:
                KnownCurrencyTable.EnsureCurrencyTable();
                var a = providers?.GetFirstCurrency(currency =>
                    isoCode.Equals(currency.CurrencyIsoCode, StringComparison.OrdinalIgnoreCase));
                var b = KnownCurrencyTable.FromIsoCode(isoCode);
                return providers?.GetFirstCurrency(currency =>
                        isoCode.Equals(currency.CurrencyIsoCode, StringComparison.OrdinalIgnoreCase)) ??
                    KnownCurrencyTable.FromIsoCode(isoCode) ??
                    UnspecifiedCurrency;
        }
    }

    private static ICurrency GetCurrency(string code) => _defaultProvider.GetCurrency(code)!;
}
