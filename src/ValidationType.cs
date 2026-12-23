namespace BitHelp.Core.Validation {

    public enum ValidationType {
        /// <summary>
        /// An unexpected failure, usually caused by an exception.
        /// </summary>
        Fatal = 0,
        /// <summary>
        /// A general validation error.
        /// </summary>
        Error = 1,
        /// <summary>
        /// The caller is identified but is not allowed to perform the operation.
        /// </summary>
        Unauthorized = 2,
        /// <summary>
        /// The requested resource was not found.
        /// </summary>
        NotFound = 3,
        /// <summary>
        /// A warning that does not make the data invalid.
        /// </summary>
        Alert = 4,
        /// <summary>
        /// The operation completed successfully.
        /// </summary>
        Success = 5,
        /// <summary>
        /// A neutral informational message.
        /// </summary>
        Info = 6,
        /// <summary>
        /// The caller could not be identified, for example missing or invalid credentials.
        /// </summary>
        Unauthenticated = 7,
        /// <summary>
        /// The caller is identified, but access to the resource is forbidden.
        /// </summary>
        Forbidden = 8,
        /// <summary>
        /// The operation succeeded but there is no content to return.
        /// </summary>
        Empty = 9
    }
}
