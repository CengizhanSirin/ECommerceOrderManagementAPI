using System.ComponentModel.DataAnnotations;

namespace ECommerceOrderManagement.AdminPanel.Models;

public static class FormText
{
    public static string? EmptyToNull(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

[AttributeUsage(AttributeTargets.Property)]
public sealed class OptionalHttpUrlAttribute : ValidationAttribute
{
    public OptionalHttpUrlAttribute()
        : base("Geçerli bir adres girin (http:// veya https:// ile başlamalı) ya da alanı boş bırakın.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string text || string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        return Uri.TryCreate(text, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}