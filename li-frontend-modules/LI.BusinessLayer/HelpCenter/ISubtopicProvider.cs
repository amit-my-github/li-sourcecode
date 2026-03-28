using LI.Model.BusinessModel.HelpCenter;

namespace LI.BusinessLayer.HelpCenter
{
    /// <summary>
    /// Interface for the subtopic provider
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISubtopicProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the subtopics list.
        /// </returns>
        SubtopicsListResponse GetSubtopics(SubtopicsRequest request);

        /// <summary>
        /// Gets the subtopics by topic identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Subtopics list response
        /// </returns>
        SubtopicsListResponse GetSubtopicsByTopicId(SubtopicsRequest request);
    }
}
