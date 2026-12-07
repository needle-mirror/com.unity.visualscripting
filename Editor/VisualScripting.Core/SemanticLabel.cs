namespace Unity.VisualScripting
{
    /// <summary>
    /// The pre-release label of a <see cref="SemanticVersion"/>.
    /// </summary>
    public enum SemanticLabel
    {
        /// <summary>
        /// No label, such as 2.0.0. It ranks above all labels except <see cref="Final"/>.
        /// </summary>
        Unspecified,
        /// <summary>
        /// An alpha version, such as 2.0.0-a.1 or 2.0.0-alpha.1.
        /// </summary>
        Alpha,
        /// <summary>
        /// A beta version, such as 2.0.0-b.1 or 2.0.0-beta.1.
        /// </summary>
        Beta,
        /// <summary>
        /// A release candidate, such as 2.0.0-rc.1.
        /// </summary>
        ReleaseCandidate,
        /// <summary>
        /// A final or hotfix version, such as 2.0.0-f.1. It ranks above all other labels.
        /// </summary>
        Final,
        /// <summary>
        /// A pre-release version, such as 2.0.0-pre.1.
        /// </summary>
        Pre,
        /// <summary>
        /// An experimental version, such as 2.0.0-exp.1. It ranks below all other labels.
        /// </summary>
        Experimental,
    }
}
