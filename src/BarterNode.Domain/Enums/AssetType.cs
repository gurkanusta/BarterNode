namespace BarterNode.Domain.Enums;

/// <summary>
/// Takas edilebilir varlık türlerini temsil eder.
/// Gayrimenkul, araç, hizmet ve yatırım araçları (altın/gümüş) karma takas edilebilir.
/// </summary>
public enum AssetType
{
    /// <summary>Gayrimenkul (ev, arsa, dükkan vb.)</summary>
    RealEstate = 0,

    /// <summary>Araç (otomobil, motosiklet, ticari araç vb.)</summary>
    Vehicle = 1,

    /// <summary>Hizmet (danışmanlık, tamirat, eğitim vb.)</summary>
    Service = 2,

    /// <summary>Altın (gram, çeyrek, yarım, tam vb.)</summary>
    Gold = 3,

    /// <summary>Gümüş</summary>
    Silver = 4,

    /// <summary>Diğer varlıklar</summary>
    Other = 5
}
