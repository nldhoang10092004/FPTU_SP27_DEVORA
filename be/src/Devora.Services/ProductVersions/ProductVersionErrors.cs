using Devora.Services.Common;

namespace Devora.Services.ProductVersions;

public static class ProductVersionErrors
{
    /// <summary>Also used when the product belongs to another seller, so that its existence is not revealed.</summary>
    public static BusinessException ProductNotFound()
    {
        return new BusinessException(
            BusinessErrorType.NotFound,
            "PRODUCT_NOT_FOUND",
            "The product was not found.");
    }

    public static BusinessException ProductNotEditable()
    {
        return new BusinessException(
            BusinessErrorType.Conflict,
            "PRODUCT_NOT_EDITABLE",
            "An archived or suspended product cannot get a new version.");
    }

    public static BusinessException LabelExists()
    {
        return new BusinessException(
            BusinessErrorType.Conflict,
            "VERSION_LABEL_EXISTS",
            "This version label already exists for the product.");
    }

    public static BusinessException InvalidFileCount()
    {
        return new BusinessException(
            BusinessErrorType.InvalidInput,
            "VERSION_FILE_COUNT_INVALID",
            $"A version needs between 1 and {ProductVersionLimits.MaxFiles} files.");
    }

    public static BusinessException FileTooLarge()
    {
        return new BusinessException(
            BusinessErrorType.InvalidInput,
            "FILE_TOO_LARGE",
            "The file exceeds the maximum size of 500 MB.");
    }

    public static BusinessException FileEmpty()
    {
        return new BusinessException(BusinessErrorType.InvalidInput, "FILE_EMPTY", "The file is empty.");
    }

    public static BusinessException InvalidFileName()
    {
        return new BusinessException(
            BusinessErrorType.InvalidInput,
            "FILE_NAME_INVALID",
            $"The file name must have between 1 and {ProductVersionLimits.MaxFileNameLength} characters.");
    }
}
