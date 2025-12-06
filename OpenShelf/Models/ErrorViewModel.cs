namespace OpenShelf.Models
{
    /// <summary>
    /// Represents error details for displaying error pages.
    /// Includes the request ID for troubleshooting.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// The unique request ID generated for this error.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Returns true only if RequestId is not null or empty.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
