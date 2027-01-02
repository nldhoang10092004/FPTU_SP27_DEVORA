namespace Devora.Services.Audit;

public interface IAuditWriter
{
    /// <summary>
    /// Adds the event to the current unit of work. It is stored together with the business change
    /// when the calling service saves, and it disappears if that change is rolled back.
    /// </summary>
    /// <exception cref="ArgumentException">The data contains a field that must never be audited.</exception>
    void Write(AuditEntry entry);
}
