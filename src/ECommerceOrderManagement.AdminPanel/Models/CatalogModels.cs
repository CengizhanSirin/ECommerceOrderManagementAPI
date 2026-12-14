using System.ComponentModel.DataAnnotations;

namespace ECommerceOrderManagement.AdminPanel.Models;

public sealed class ProductListItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public decimal PriceAmount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public string? BrandName { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}

public sealed class ProductDetail
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Sku { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal PriceAmount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public Guid CategoryId { get; init; }
    public Guid? BrandId { get; init; }
    public bool IsActive { get; init; }
    public string? MainImageUrl { get; init; }
}

public sealed class ProductFormModel
{
    private string? _description;
    private string? _mainImageUrl;

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [MaxLength(FieldLimits.ProductName, ErrorMessage = "Ürün adı en fazla 200 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "URL adı zorunludur.")]
    [MaxLength(FieldLimits.ProductSlug, ErrorMessage = "URL adı en fazla 220 karakter olabilir.")]
    [RegularExpression("^[a-zA-Z0-9]+(?:-[a-zA-Z0-9]+)*$", ErrorMessage = "URL adı sadece harf, rakam ve tire içerebilir (ör. kablosuz-kulaklik).")]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Stok kodu (SKU) zorunludur.")]
    [MaxLength(FieldLimits.ProductSku, ErrorMessage = "Stok kodu en fazla 100 karakter olabilir.")]
    public string Sku { get; set; } = string.Empty;

    [Range(0, 100_000_000, ErrorMessage = "Fiyat 0 veya daha büyük olmalıdır.")]
    public decimal PriceAmount { get; set; }

    [Required(ErrorMessage = "Para birimi zorunludur.")]
    [StringLength(FieldLimits.Currency, MinimumLength = FieldLimits.Currency, ErrorMessage = "Para birimi 3 karakter olmalıdır (ör. TRY).")]
    public string Currency { get; set; } = "TRY";

    [Required(ErrorMessage = "Kategori seçmelisiniz.")]
    public Guid? CategoryId { get; set; }

    public Guid? BrandId { get; set; }

    [MaxLength(FieldLimits.ProductDescription, ErrorMessage = "Açıklama en fazla 4000 karakter olabilir.")]
    public string? Description
    {
        get => _description;
        set => _description = FormText.EmptyToNull(value);
    }

    [MaxLength(FieldLimits.Url, ErrorMessage = "Görsel adresi en fazla 2048 karakter olabilir.")]
    [OptionalHttpUrl]
    public string? MainImageUrl
    {
        get => _mainImageUrl;
        set => _mainImageUrl = FormText.EmptyToNull(value);
    }

    [Range(0, int.MaxValue, ErrorMessage = "Başlangıç stoğu negatif olamaz.")]
    public int InitialQuantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Kritik stok seviyesi negatif olamaz.")]
    public int ReorderLevel { get; set; } = 5;
}

public sealed class CategoryItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public bool IsActive { get; init; }
    public string? ImageUrl { get; init; }
    public int DisplayOrder { get; init; }
}

public sealed class CategoryFormModel
{
    private string? _description;
    private string? _imageUrl;

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [MaxLength(FieldLimits.CategoryName, ErrorMessage = "Kategori adı en fazla 150 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "URL adı zorunludur.")]
    [MaxLength(FieldLimits.CategorySlug, ErrorMessage = "URL adı en fazla 180 karakter olabilir.")]
    [RegularExpression("^[a-zA-Z0-9]+(?:-[a-zA-Z0-9]+)*$", ErrorMessage = "URL adı sadece harf, rakam ve tire içerebilir (ör. erkek-giyim).")]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(FieldLimits.CategoryDescription, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Description
    {
        get => _description;
        set => _description = FormText.EmptyToNull(value);
    }

    [MaxLength(FieldLimits.Url, ErrorMessage = "Görsel adresi en fazla 2048 karakter olabilir.")]
    [OptionalHttpUrl]
    public string? ImageUrl
    {
        get => _imageUrl;
        set => _imageUrl = FormText.EmptyToNull(value);
    }

    [Range(0, int.MaxValue, ErrorMessage = "Görüntülenme sırası 0 veya daha büyük olmalıdır.")]
    public int DisplayOrder { get; set; }
}

public sealed class BrandItem
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? LogoUrl { get; init; }
    public bool IsActive { get; init; }
}

public sealed class BrandFormModel
{
    private string? _description;
    private string? _logoUrl;

    [Required(ErrorMessage = "Marka adı zorunludur.")]
    [MaxLength(FieldLimits.BrandName, ErrorMessage = "Marka adı en fazla 150 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "URL adı zorunludur.")]
    [MaxLength(FieldLimits.BrandSlug, ErrorMessage = "URL adı en fazla 180 karakter olabilir.")]
    [RegularExpression("^[a-zA-Z0-9]+(?:-[a-zA-Z0-9]+)*$", ErrorMessage = "URL adı sadece harf, rakam ve tire içerebilir (ör. nike).")]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(FieldLimits.BrandDescription, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Description
    {
        get => _description;
        set => _description = FormText.EmptyToNull(value);
    }

    [MaxLength(FieldLimits.Url, ErrorMessage = "Logo adresi en fazla 2048 karakter olabilir.")]
    [OptionalHttpUrl]
    public string? LogoUrl
    {
        get => _logoUrl;
        set => _logoUrl = FormText.EmptyToNull(value);
    }
}