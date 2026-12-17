using Mexc.Net.Enums;

namespace Mexc.Net.Objects.Models.Futures
{
    /// <summary>
    /// Contract info
    /// </summary>
    public record MexcContract
    {
        /// <summary>
        /// ["<c>symbol</c>"] Symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>displayName</c>"] Display name
        /// </summary>
        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>displayNameEn</c>"] Display name in  English
        /// </summary>
        [JsonPropertyName("displayNameEn")]
        public string DisplayNameEnglish { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>positionOpenType</c>"] Position open type
        /// </summary>
        [JsonPropertyName("positionOpenType")]
        public PositionOpenType PositionOpenType { get; set; }
        /// <summary>
        /// ["<c>baseCoin</c>"] Base asset
        /// </summary>
        [JsonPropertyName("baseCoin")]
        public string BaseAsset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>baseCoinName</c>"] Base asset name
        /// </summary>
        [JsonPropertyName("baseCoinName")]
        public string BaseAssetName { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>quoteCoin</c>"] Quote asset
        /// </summary>
        [JsonPropertyName("quoteCoin")]
        public string QuoteAsset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>quoteCoinName</c>"] Quote asset name
        /// </summary>
        [JsonPropertyName("quoteCoinName")]
        public string QuoteAssetName { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>settleCoin</c>"] Settle asset
        /// </summary>
        [JsonPropertyName("settleCoin")]
        public string SettleAsset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>contractSize</c>"] Contract size
        /// </summary>
        [JsonPropertyName("contractSize")]
        public decimal ContractSize { get; set; }
        /// <summary>
        /// ["<c>minLeverage</c>"] Min leverage
        /// </summary>
        [JsonPropertyName("minLeverage")]
        public decimal MinLeverage { get; set; }
        /// <summary>
        /// ["<c>maxLeverage</c>"] Max leverage
        /// </summary>
        [JsonPropertyName("maxLeverage")]
        public decimal MaxLeverage { get; set; }
        /// <summary>
        /// ["<c>priceScale</c>"] Price scale
        /// </summary>
        [JsonPropertyName("priceScale")]
        public decimal PriceScale { get; set; }
        /// <summary>
        /// ["<c>volScale</c>"] Volume scale
        /// </summary>
        [JsonPropertyName("volScale")]
        public decimal VolumeScale { get; set; }
        /// <summary>
        /// ["<c>amountScale</c>"] Quantity scale
        /// </summary>
        [JsonPropertyName("amountScale")]
        public decimal QuantityScale { get; set; }
        /// <summary>
        /// ["<c>priceUnit</c>"] Price unit
        /// </summary>
        [JsonPropertyName("priceUnit")]
        public decimal PriceUnit { get; set; }
        /// <summary>
        /// ["<c>volUnit</c>"] Volume unit
        /// </summary>
        [JsonPropertyName("volUnit")]
        public decimal VolumeUnit { get; set; }
        /// <summary>
        /// ["<c>minVol</c>"] Min quantity
        /// </summary>
        [JsonPropertyName("minVol")]
        public decimal MinQuantity { get; set; }
        /// <summary>
        /// ["<c>maxVol</c>"] Max quantity
        /// </summary>
        [JsonPropertyName("maxVol")]
        public decimal MaxQuantity { get; set; }
        /// <summary>
        /// ["<c>bidLimitPriceRate</c>"] Bid limit price rate
        /// </summary>
        [JsonPropertyName("bidLimitPriceRate")]
        public decimal BidLimitPriceRate { get; set; }
        /// <summary>
        /// ["<c>askLimitPriceRate</c>"] Ask limit price rate
        /// </summary>
        [JsonPropertyName("askLimitPriceRate")]
        public decimal AskLimitPriceRate { get; set; }
        /// <summary>
        /// ["<c>takerFeeRate</c>"] Taker fee rate
        /// </summary>
        [JsonPropertyName("takerFeeRate")]
        public decimal TakerFeeRate { get; set; }
        /// <summary>
        /// ["<c>makerFeeRate</c>"] Maker fee rate
        /// </summary>
        [JsonPropertyName("makerFeeRate")]
        public decimal MakerFeeRate { get; set; }
        /// <summary>
        /// ["<c>maintenanceMarginRate</c>"] Maintenance margin rate
        /// </summary>
        [JsonPropertyName("maintenanceMarginRate")]
        public decimal MaintenanceMarginRate { get; set; }
        /// <summary>
        /// ["<c>initialMarginRate</c>"] Initial margin rate
        /// </summary>
        [JsonPropertyName("initialMarginRate")]
        public decimal InitialMarginRate { get; set; }
        /// <summary>
        /// ["<c>riskBaseVol</c>"] Risk base volume
        /// </summary>
        [JsonPropertyName("riskBaseVol")]
        public decimal RiskBaseVolume { get; set; }
        /// <summary>
        /// ["<c>riskIncrVol</c>"] Risk increase volume
        /// </summary>
        [JsonPropertyName("riskIncrVol")]
        public decimal RiskIncreaseVolume { get; set; }
        /// <summary>
        /// ["<c>riskIncrMmr</c>"] Risk increase maintenance margin rate
        /// </summary>
        [JsonPropertyName("riskIncrMmr")]
        public decimal RiskIncreaseMmr { get; set; }
        /// <summary>
        /// ["<c>riskIncrImr</c>"] Risk increase imr
        /// </summary>
        [JsonPropertyName("riskIncrImr")]
        public decimal RiskIncreaseImr { get; set; }
        /// <summary>
        /// ["<c>riskLevelLimit</c>"] Risk level limit
        /// </summary>
        [JsonPropertyName("riskLevelLimit")]
        public decimal RiskLevelLimit { get; set; }
        /// <summary>
        /// ["<c>priceCoefficientVariation</c>"] Price coefficient variation
        /// </summary>
        [JsonPropertyName("priceCoefficientVariation")]
        public decimal PriceCoefficientVariation { get; set; }
        /// <summary>
        /// ["<c>indexOrigin</c>"] Index origin
        /// </summary>
        [JsonPropertyName("indexOrigin")]
        public string[] IndexOrigin { get; set; } = [];
        /// <summary>
        /// ["<c>maxNumOrders</c>"] Max number of orders
        /// </summary>
        [JsonPropertyName("maxNumOrders")]
        public int[] MaxNumberOfOrders { get; set; } = [];
        /// <summary>
        /// ["<c>state</c>"] Status
        /// </summary>
        [JsonPropertyName("state")]
        public ContractStatus ContractStatus { get; set; }
        /// <summary>
        /// ["<c>isNew</c>"] Is new
        /// </summary>
        [JsonPropertyName("isNew")]
        public bool IsNew { get; set; }
        /// <summary>
        /// ["<c>isHot</c>"] Is hot
        /// </summary>
        [JsonPropertyName("isHot")]
        public bool IsHot { get; set; }
        /// <summary>
        /// ["<c>isHidden</c>"] Is hidden
        /// </summary>
        [JsonPropertyName("isHidden")]
        public bool IsHidden { get; set; }
        /// <summary>
        /// ["<c>conceptPlate</c>"] Concept plate
        /// </summary>
        [JsonPropertyName("conceptPlate")]
        public string[] ConceptPlate { get; set; } = [];
        /// <summary>
        /// ["<c>conceptPlateId</c>"] Concept plate id
        /// </summary>
        [JsonPropertyName("conceptPlateId")]
        public long[] ConceptPlateId { get; set; } = [];
        /// <summary>
        /// ["<c>riskLimitType</c>"] Risk limit type
        /// </summary>
        [JsonPropertyName("riskLimitType")]
        public RiskLimitType RiskLimitType { get; set; }
        /// <summary>
        /// ["<c>marketOrderMaxLevel</c>"] Market order max level
        /// </summary>
        [JsonPropertyName("marketOrderMaxLevel")]
        public int MarketOrderMaxLevel { get; set; }
        /// <summary>
        /// ["<c>marketOrderPriceLimitRate1</c>"] Market order price limit rate 1
        /// </summary>
        [JsonPropertyName("marketOrderPriceLimitRate1")]
        public decimal MarketOrderPriceLimitRate1 { get; set; }
        /// <summary>
        /// ["<c>marketOrderPriceLimitRate2</c>"] Market order price limit rate 2
        /// </summary>
        [JsonPropertyName("marketOrderPriceLimitRate2")]
        public decimal MarketOrderPriceLimitRate2 { get; set; }
        /// <summary>
        /// ["<c>triggerProtect</c>"] Trigger protect
        /// </summary>
        [JsonPropertyName("triggerProtect")]
        public decimal TriggerProtect { get; set; }
        /// <summary>
        /// ["<c>appraisal</c>"] Appraisal
        /// </summary>
        [JsonPropertyName("appraisal")]
        public decimal Appraisal { get; set; }
        /// <summary>
        /// ["<c>showAppraisalCountdown</c>"] Show appraisal countdown
        /// </summary>
        [JsonPropertyName("showAppraisalCountdown")]
        public bool ShowAppraisalCountdown { get; set; }
        /// <summary>
        /// ["<c>automaticDelivery</c>"] Automatic delivery
        /// </summary>
        [JsonPropertyName("automaticDelivery")]
        public bool AutomaticDelivery { get; set; }
        /// <summary>
        /// ["<c>apiAllowed</c>"] Api allowed
        /// </summary>
        [JsonPropertyName("apiAllowed")]
        public bool ApiAllowed { get; set; }
        /// <summary>
        /// ["<c>depthStepList</c>"] Api allowed
        /// </summary>
        [JsonPropertyName("depthStepList")]
        public string[] DepthStepList { get; set; } = [];
        /// <summary>
        /// ["<c>feeRateMode</c>"] Fee rate mode
        /// </summary>
        [JsonPropertyName("feeRateMode")]
        public string FeeRateMode { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>futureType</c>"] Future type
        /// </summary>
        [JsonPropertyName("futureType")]
        public int FuturesType { get; set; }
        /// <summary>
        /// ["<c>liquidationFeeRate</c>"] Liquidation fee rate
        /// </summary>
        [JsonPropertyName("liquidationFeeRate")]
        public decimal LiquidationFeeRate { get; set; }
        /// <summary>
        /// ["<c>limitMaxVol</c>"] Limit order max size
        /// </summary>
        [JsonPropertyName("limitMaxVol")]
        public decimal MaxOrderQuantityLimit { get; set; }
        /// <summary>
        /// ["<c>openingTime</c>"] Opening timestamp
        /// </summary>
        [JsonPropertyName("openingTime")]
        public DateTime? OpenTime { get; set; }
        /// <summary>
        /// ["<c>riskLimitMode</c>"] Risk limit mode
        /// </summary>
        [JsonPropertyName("riskLimitMode")]
        public string RiskLimitMode { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>riskLongShortSwitch</c>"] Risk long short switch
        /// </summary>
        [JsonPropertyName("riskLongShortSwitch")]
        public bool RiskLongShortSwitch { get; set; }
        /// <summary>
        /// ["<c>countryConfigContractMaxLeverage</c>"] Country specific max leverage
        /// </summary>
        [JsonPropertyName("countryConfigContractMaxLeverage")]
        public int? CountryConfigContractMaxLeverage { get; set; }
        /// <summary>
        /// ["<c>baseCoinIconUrl</c>"] Base asset icon url
        /// </summary>
        [JsonPropertyName("baseCoinIconUrl")]
        public string? BaseAssetIconUrl { get; set; }
        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }
        /// <summary>
        /// ["<c>baseCoinId</c>"] Base asset id
        /// </summary>
        [JsonPropertyName("baseCoinId")]
        public string BaseAssetId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>threshold</c>"] Threshold
        /// </summary>
        [JsonPropertyName("threshold")]
        public decimal? ThreshHold { get; set; }
        /// <summary>
        /// ["<c>vid</c>"] Vid
        /// </summary>
        [JsonPropertyName("vid")]
        public string? Vid { get; set; }
        /// <summary>
        /// ["<c>fn</c>"] Localized name
        /// </summary>
        [JsonPropertyName("fn")]
        public string? LocalName { get; set; }
        /// <summary>
        /// ["<c>createTime</c>"] Create time
        /// </summary>
        [JsonPropertyName("createTime")]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// ["<c>showBeforeOpen</c>"] Show before open
        /// </summary>
        [JsonPropertyName("showBeforeOpen")]
        public bool ShowBeforeOpen { get; set; }
        /// <summary>
        /// ["<c>isMaxLeverage</c>"] Is max leverage
        /// </summary>
        [JsonPropertyName("isMaxLeverage")]
        public bool IsMaxLeverage { get; set; }
        /// <summary>
        /// ["<c>isZeroFeeRate</c>"] Is zero fee rate
        /// </summary>
        [JsonPropertyName("isZeroFeeRate")]
        public bool IsZeroFeeRate { get; set; }
        /// <summary>
        /// ["<c>isZeroFeeSymbol</c>"] Is zero fee symbol
        /// </summary>
        [JsonPropertyName("isZeroFeeSymbol")]
        public bool IsZeroFeeSymbol { get; set; }
        /// <summary>
        /// ["<c>stopOnlyFair</c>"] Stop only fair
        /// </summary>
        [JsonPropertyName("stopOnlyFair")]
        public bool StopOnlyFair { get; set; }
        /// <summary>
        /// ["<c>preMarket</c>"] Pre market
        /// </summary>
        [JsonPropertyName("preMarket")]
        public bool PreMarket { get; set; }
        /// <summary>
        /// ["<c>tempMaxLeverageLimited</c>"] Temp max leverage limited
        /// </summary>
        [JsonPropertyName("tempMaxLeverageLimited")]
        public bool TempMaxLeverageLimited { get; set; }
        /// <summary>
        /// ["<c>tempMaxLeverageReason</c>"] Temp max leverage reason
        /// </summary>
        [JsonPropertyName("tempMaxLeverageReason")]
        public string? TempMaxLeverageReason { get; set; }
        /// <summary>
        /// ["<c>tempMaxLeverage</c>"] Temp max leverage
        /// </summary>
        [JsonPropertyName("tempMaxLeverage")]
        public decimal? TempMaxLeverage { get; set; }
        /// <summary>
        /// ["<c>regularMaxLeverage</c>"] Regular max leverage
        /// </summary>
        [JsonPropertyName("regularMaxLeverage")]
        public decimal RegularMaxLeverage { get; set; }
        /// <summary>
        /// ["<c>feeRateType</c>"] Fee rate type
        /// </summary>
        [JsonPropertyName("feeRateType")]
        public FeeRateType FeeRateType { get; set; }
        /// <summary>
        /// ["<c>openingCountdownOption</c>"] Opening countdown show option
        /// </summary>
        [JsonPropertyName("openingCountdownOption")]
        public int? OpeningCountdownOption { get; set; }
        /// <summary>
        /// ["<c>type</c>"] Type, 1 = normal, 2 = suspended
        /// </summary>
        [JsonPropertyName("type")]
        public int Type { get; set; }
        /// <summary>
        /// ["<c>riskLimitCustom</c>"] Custom risk limit list in CUSTOM mode
        /// </summary>
        [JsonPropertyName("riskLimitCustom")]
        public MexcCustomRiskLimit[] CustomRiskLimits { get; set; } = [];
        /// <summary>
        /// ["<c>tempFeeRateEffectiveStartTime</c>"] Temp fee rate start time
        /// </summary>
        [JsonPropertyName("tempFeeRateEffectiveStartTime")]
        public DateTime? TempFeeRateStartTime { get; set; }
        /// <summary>
        /// ["<c>tempFeeRateEffectiveEndTime</c>"] Temp fee rate end time
        /// </summary>
        [JsonPropertyName("tempFeeRateEffectiveEndTime")]
        public DateTime? TempFeeRateEndTime { get; set; }
        /// <summary>
        /// ["<c>deliveryTime</c>"] Delivery time
        /// </summary>
        [JsonPropertyName("deliveryTime")]
        public DateTime? DeliveryTime { get; set; }
        /// <summary>
        /// ["<c>riskLimitRate</c>"] Risk limit rate
        /// </summary>
        [JsonPropertyName("riskLimitRate")]
        public decimal? RiskLimitRate { get; set; }
        /// <summary>
        /// ["<c>ak</c>"] Ak
        /// </summary>
        [JsonPropertyName("ak")]
        public bool? Ak { get; set; }
        /// <summary>
        /// ["<c>tieredDealAmount</c>"] Tiered deal amount
        /// </summary>
        [JsonPropertyName("tieredDealAmount")]
        public decimal? TieredDealAmount { get; set; }
        /// <summary>
        /// ["<c>tieredEffectiveDay</c>"] Tiered effective day
        /// </summary>
        [JsonPropertyName("tieredEffectiveDay")]
        public decimal? TieredEffectiveDay { get; set; }
        /// <summary>
        /// ["<c>tieredAppointContract</c>"] Tiered appoint contract
        /// </summary>
        [JsonPropertyName("tieredAppointContract")]
        public bool? TieredAppointContract { get; set; }
        /// <summary>
        /// ["<c>tieredExcludeContractId</c>"] Tiered exclude contract ID
        /// </summary>
        [JsonPropertyName("tieredExcludeContractId")]
        public bool? TieredExcludeContractId { get; set; }
        /// <summary>
        /// ["<c>tieredContractIds</c>"] Tiered contract IDs
        /// </summary>
        [JsonPropertyName("tieredContractIds")]
        public long[]? TieredContractIds { get; set; }
        /// <summary>
        /// ["<c>tieredExcludeZeroFee</c>"] Tiered exclude zero fee
        /// </summary>
        [JsonPropertyName("tieredExcludeZeroFee")]
        public bool? TieredExcludeZeroFee { get; set; }
        /// <summary>
        /// ["<c>statisticType</c>"] Statistics type
        /// </summary>
        [JsonPropertyName("statisticType")]
        public string? StatisticType { get; set; }
        /// <summary>
        /// ["<c>dealAmountStatisticRange</c>"] Deal amount statistic range
        /// </summary>
        [JsonPropertyName("dealAmountStatisticRange")]
        public string? DealAmountStatisticRange { get; set; }
        /// <summary>
        /// ["<c>fixedStartTime</c>"] Fixed start time
        /// </summary>
        [JsonPropertyName("fixedStartTime")]
        public DateTime? FixedStartTime { get; set; }
        /// <summary>
        /// ["<c>fixedEndTime</c>"] Fixed end time
        /// </summary>
        [JsonPropertyName("fixedEndTime")]
        public DateTime? FixedEndTime { get; set; }
    }

    /// <summary>
    /// Custom risk limit
    /// </summary>
    public record MexcCustomRiskLimit
    {
        /// <summary>
        /// ["<c>level</c>"] Level
        /// </summary>
        [JsonPropertyName("level")]
        public int Level { get; set; }
        /// <summary>
        /// ["<c>maxVol</c>"] Max volume for this level
        /// </summary>
        [JsonPropertyName("maxVol")]
        public decimal MaxVolume { get; set; }
        /// <summary>
        /// ["<c>mmr</c>"] Maintenance margin rate
        /// </summary>
        [JsonPropertyName("mmr")]
        public decimal MaintenanceMarginRate { get; set; }
        /// <summary>
        /// ["<c>imr</c>"] Initial margin rate
        /// </summary>
        [JsonPropertyName("imr")]
        public decimal InitialMarginRate { get; set; }
        /// <summary>
        /// ["<c>maxLeverage</c>"] Max leverage setting
        /// </summary>
        [JsonPropertyName("maxLeverage")]
        public int MaxLeverage { get; set; }
    }
}
