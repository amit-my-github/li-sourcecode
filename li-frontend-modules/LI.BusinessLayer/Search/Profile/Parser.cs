using LI.BusinessLayer.Search.Query;
using LI.Core.Extensions;
using LI.Model.BusinessModel.SearchV2.Profile;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Profile parser class
    /// </summary>
    public class Parser : BusinessBase, IParser
    {
        #region Member variables

        /// <summary>
        /// The extended result
        /// </summary>
        private ExtendedResult _extendedResult;

        /// <summary>
        /// The text query placeholder
        /// </summary>
        private const string SearchNumberRegex = @"(concept\/[a-zA-Z_]+)";

        /// <summary>
        /// The negative occur
        /// </summary>
        private const string NegativeOccur = "-";

        /// <summary>
        /// The extended query terms
        /// </summary>
        private ICollection<ExtendedQueryTerm> _extendedQueryTerms;

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns profile data</returns>
        public ProfileData Parse(ExtendedResult request)
        {
            ProfileData profileResponse = null;
            if (request != null)
            {
                _extendedResult = request;
                profileResponse = new ProfileData();
                profileResponse.AutoFilters.AddRange(ParseAutoFilters());
                profileResponse.PowerFilters.AddRange(ParsePowerFilters());
                if (_extendedResult?.QueryTerms?.Count > 0)
                {
                    _extendedQueryTerms = _extendedResult.QueryTerms.Select(x => new ExtendedQueryTerm
                    {
                        QueryTerms = x
                    }).ToList();
                    profileResponse.References.AddRange(ParseReferences());
                    profileResponse.ThesaurusTerms.AddRange(ParseThesaurusTerms());
                    profileResponse.OtherTerms.AddRange(ParseOtherTerms());
                }
            }
            return profileResponse;
        }

        /// <summary>
        /// Determines whether the specified occur is negative.
        /// </summary>
        /// <param name="occur">The occur.</param>
        /// <returns>
        ///   <c>true</c> if the specified occur is negative; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsNegativeOccur(string occur)
        {
            return string.Equals(occur, NegativeOccur, StringComparison.Ordinal);
        }

        /// <summary>
        /// Parses the automatic filters.
        /// </summary>
        /// <returns>
        /// Returns collection of auto filters
        /// </returns>
        private ICollection<AutoFilterInformation> ParseAutoFilters()
        {
            List<AutoFilterInformation> autoFilters = null;
            if (_extendedResult?.AutoFilters?.Count > 0)
            {
                autoFilters = _extendedResult.AutoFilters.Where(a => a != null).Select(a => new AutoFilterInformation { Text = a.Value, IsNegative = IsNegativeOccur(a.Occur) }).ToList();
            }
            return autoFilters;
        }

        /// <summary>
        /// Parses the power filters.
        /// </summary>
        /// <returns>
        /// Returns collection of power filter
        /// </returns>
        private ICollection<string> ParsePowerFilters()
        {
            List<string> powerFilters = null;
            if (_extendedResult?.PowerFilters?.Count > 0)
            {
                powerFilters = _extendedResult.PowerFilters.Where(a => a != null && !string.Equals(a.Occur, "-", StringComparison.Ordinal)).Select(a => QueryTermUtility.CleanupTerm(a.Value)).OrderBy(s => s).ToList();
            }
            return powerFilters;
        }

        /// <summary>
        /// Parses the references.
        /// </summary>
        /// <returns>
        /// Returns collection of references
        /// </returns>
        private ICollection<ThesaurusTerm> ParseReferences()
        {
            List<ThesaurusTerm> references = null;
            if (_extendedQueryTerms?.Count > 0)
            {
                var documentReference = _extendedQueryTerms.Where(qt => string.Equals(qt.QueryTerms.Id, ExtendedResultElement.DocumentReference, StringComparison.OrdinalIgnoreCase) || string.Equals(qt.QueryTerms.Id, ExtendedResultElement.ParliamentaryDossier, StringComparison.OrdinalIgnoreCase)).Select(qt => qt).FirstOrDefault();
                if (documentReference?.QueryTerms.Concepts?.Count > 0)
                {
                    references = new List<ThesaurusTerm>();
                    foreach (var concept in documentReference.QueryTerms.Concepts)
                    {
                        if (!references.Exists(x => string.Equals(x.Term, concept.Term, StringComparison.OrdinalIgnoreCase)))
                        {
                            documentReference.IsMapped = true;
                            var reference = new ThesaurusTerm
                            {
                                Term = QueryTermUtility.CleanupTerm(concept.Term)
                            };
                            reference.Synonyms.AddRange(concept.Synonyms);
                            references.Add(reference);
                        }
                    }
                }
            }
            return references;
        }

        /// <summary>
        /// Parses the other terms.
        /// </summary>
        /// <returns>
        /// Returns collection of other terms
        /// </returns>
        private ICollection<Term> ParseOtherTerms()
        {
            var otherTerms = new List<Term>();
            otherTerms.AddRange(ParseWords());
            otherTerms.AddRange(ParseParts());
            otherTerms.AddRange(ParseMainConcept());
            otherTerms.AddRange(ParseChildConcept());
            otherTerms.AddRange(ParseNumber());
            otherTerms.AddRange(ParseUnmappedQueryTerm());
            return otherTerms.OrderByDescending(t => t.Field).ToList();
        }

        /// <summary>
        /// Parses the thesaurus terms.
        /// </summary>
        /// <returns>
        /// Returns collection of thesaurus terms
        /// </returns>
        private ICollection<ThesaurusTerm> ParseThesaurusTerms()
        {
            List<ThesaurusTerm> thesaurusTerms = null;
            if (_extendedQueryTerms?.Count > 0)
            {
                var concept = _extendedQueryTerms.Where(qt => string.Equals(qt.QueryTerms.Id, ExtendedResultElement.Concept, StringComparison.OrdinalIgnoreCase)).Select(qt => qt).FirstOrDefault();
                var hasTerms = concept?.QueryTerms.Concepts.HasItem();
                if (hasTerms.HasValue && hasTerms.Value)
                {
                    concept.IsMapped = true;
                    thesaurusTerms = concept.QueryTerms.Concepts.Where(c => !string.IsNullOrWhiteSpace(c.Id) && c.Id.StartsWith(ExtendedResultElement.LithThesaurus, StringComparison.OrdinalIgnoreCase)).GroupBy(c => c.Term).Select(c => GetThesaurusTerm(c.First())).ToList();
                }
            }
            return thesaurusTerms;
        }

        /// <summary>
        /// Gets the thesaurus term.
        /// </summary>
        /// <param name="concept">The concept item.</param>
        /// <returns>
        /// Returns Thesaurus term
        /// </returns>
        private static ThesaurusTerm GetThesaurusTerm(Concept concept)
        {
            ThesaurusTerm thesaurusTerm = null;
            if (!string.IsNullOrWhiteSpace(concept?.Id) && concept.Id.StartsWith(ExtendedResultElement.LithThesaurus, StringComparison.OrdinalIgnoreCase))
            {
                thesaurusTerm = new ThesaurusTerm { Term = concept.Term };
                thesaurusTerm.Synonyms.AddRange(concept.Synonyms);
                if (concept.NarrowTerms?.Count > 0)
                {
                    thesaurusTerm.NarrowTerms.AddRange(concept.NarrowTerms.Where(x => x != null).SelectMany(GetNarrowTerms).ToList());
                }
            }
            return thesaurusTerm;
        }

        /// <summary>
        /// Gets the narrow terms.
        /// </summary>
        /// <param name="concept">The concept.</param>
        /// <returns>
        /// Returns List of narrow terms
        /// </returns>
        private static List<ThesaurusTerm> GetNarrowTerms(Concept concept)
        {
            var narrowTerms = new List<ThesaurusTerm>();
            var narrowTerm = new ThesaurusTerm { Term = concept.Term };
            narrowTerm.Synonyms.AddRange(concept.Synonyms);
            narrowTerms.Add(narrowTerm);
            if (concept.NarrowTerms?.Count > 0)
            {
                narrowTerms.AddRange(concept.NarrowTerms.Where(x => x != null).SelectMany(GetNarrowTerms).ToList());
            }
            return narrowTerms;
        }

        /// <summary>
        /// Parses the main concept.
        /// </summary>
        /// <returns>
        /// Returns collection of terms
        /// </returns>
        private ICollection<Term> ParseMainConcept()
        {
            var terms = new List<Term>();
            if (_extendedQueryTerms?.Count > 0)
            {
                foreach (var qt in _extendedQueryTerms.Where(qt => Regex.IsMatch(qt.QueryTerms.Id, SearchNumberRegex, RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60)) && !string.Equals(qt.QueryTerms.Id, ExtendedResultElement.DocumentReference, StringComparison.OrdinalIgnoreCase) && !string.Equals(qt.QueryTerms.Id, ExtendedResultElement.ParliamentaryDossier, StringComparison.OrdinalIgnoreCase)))
                {
                    qt.IsMapped = true;
                    terms.AddRange(qt.QueryTerms.Concepts.GroupBy(c => new { c.Term, c.Occur }).Select(c => new Term { Field = GetMainConceptFieldName(qt.QueryTerms.Id), Value = QueryTermUtility.CleanupTerm(c.Key.Term), IsNegative = IsNegativeOccur(c.Key.Occur) }));
                }
            }
            return terms;
        }

        /// <summary>
        /// Gets the name of the main concept field.
        /// </summary>
        /// <param name="concept">The concept.</param>
        /// <returns>Returns field name</returns>
        private static string GetMainConceptFieldName(string concept)
        {
            var field = concept;
            if (!string.IsNullOrWhiteSpace(concept))
            {
                var conceptItems = concept.ToList("/");
                if (conceptItems?.Count > 1)
                {
                    field = conceptItems[1];
                }
            }
            return field;
        }

        /// <summary>
        /// Parses the child concept.
        /// </summary>
        /// <returns>
        /// Returns collection of term
        /// </returns>
        private ICollection<Term> ParseChildConcept()
        {
            var terms = new List<Term>();
            if (_extendedQueryTerms?.Count > 0)
            {
                var conceptTerm = _extendedQueryTerms.Where(qt => string.Equals(qt.QueryTerms.Id, ExtendedResultElement.Concept, StringComparison.OrdinalIgnoreCase)).Select(qt => qt).FirstOrDefault();
                if (conceptTerm?.QueryTerms.Concepts?.Count > 0)
                {
                    conceptTerm.IsMapped = true;
                    var childConceptGroup = conceptTerm.QueryTerms.Concepts.Where(c => !(!string.IsNullOrWhiteSpace(c.Id) && c.Id.StartsWith(ExtendedResultElement.LithThesaurus, StringComparison.OrdinalIgnoreCase))).GroupBy(c => new { c.Term, c.Occur }).ToList();
                    if (childConceptGroup.HasItem())
                    {
                        terms.AddRange(childConceptGroup.Select(c => new Term { Field = GetChildConceptFieldName(c.First().Id), Value = c.Key.Term, IsNegative = IsNegativeOccur(c.Key.Occur) }).ToList());
                    }
                }
            }
            return terms;
        }

        /// <summary>
        /// Gets the name of the child concept field.
        /// </summary>
        /// <param name="concept">The concept.</param>
        /// <returns>Returns field name</returns>
        private static string GetChildConceptFieldName(string concept)
        {
            return !string.IsNullOrWhiteSpace(concept) ? concept.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries)[0] : string.Empty;
        }

        /// <summary>
        /// Parses the words.
        /// </summary>
        /// <returns>
        /// Returns collection of terms
        /// </returns>
        private ICollection<Term> ParseWords()
        {
            var terms = new List<Term>();
            if (_extendedQueryTerms?.Count > 0)
            {
                foreach (var qt in _extendedQueryTerms.Where(qt => string.Equals(qt.QueryTerms.Id, ExtendedResultElement.Word, StringComparison.OrdinalIgnoreCase) || string.Equals(qt.QueryTerms.Id, ExtendedResultElement.Phrase, StringComparison.OrdinalIgnoreCase)))
                {
                    qt.IsMapped = true;
                    var termValue = terms.Select(t => t.Value).ToList();
                    terms.AddRange(qt.QueryTerms.Concepts.Where(c => !termValue.Contains(c.Term, StringComparer.OrdinalIgnoreCase)).GroupBy(c => new { c.Term, c.Occur }).Select(c => new Term { Value = c.Key.Term, Field = qt.QueryTerms.Id, IsNegative = IsNegativeOccur(c.Key.Occur) }));
                }
            }
            return terms;
        }

        /// <summary>
        /// Parses the number.
        /// </summary>
        /// <returns>
        /// Returns collection of terms
        /// </returns>
        private ICollection<Term> ParseNumber()
        {
            var terms = new List<Term>();
            if (_extendedQueryTerms?.Count > 0)
            {
                var numbers = _extendedQueryTerms.FirstOrDefault(qt => string.Equals(qt.QueryTerms.Id, ExtendedResultElement.Number, StringComparison.OrdinalIgnoreCase));
                const bool isMap = true;
                if (numbers?.QueryTerms?.Concepts.Count > 0)
                {
                    numbers.IsMapped = isMap;
                    terms.AddRange(numbers.QueryTerms.Concepts.GroupBy(c => new { c.Term, c.Occur }).Select(c => new Term { Value = c.Key.Term, Field = ExtendedResultElement.Number, IsNegative = IsNegativeOccur(c.Key.Occur) }));
                }
            }
            return terms;
        }

        /// <summary>
        /// Parses the unmapped query term.
        /// </summary>
        /// <returns>
        /// Returns collection of terms
        /// </returns>
        private ICollection<Term> ParseUnmappedQueryTerm()
        {
            var terms = new List<Term>();
            if (_extendedQueryTerms?.Count > 0)
            {
                foreach (var qt in _extendedQueryTerms.Where(qt => !qt.IsMapped).Select(qt => qt.QueryTerms))
                {
                    var termValue = terms.Select(t => t.Value).ToList();
                    terms.AddRange(qt.Concepts.Where(c => !termValue.Contains(c.Term, StringComparer.OrdinalIgnoreCase)).GroupBy(c => new { c.Term, c.Occur }).Select(c => new Term { Value = c.Key.Term, Field = qt.Id, IsNegative = IsNegativeOccur(c.Key.Occur) }));
                }
            }
            return terms;
        }

        /// <summary>
        /// Parses the parts.
        /// </summary>
        /// <returns>
        /// Returns collection of terms
        /// </returns>
        private ICollection<Term> ParseParts()
        {
            var terms = new List<Term>();
            if (_extendedQueryTerms?.Count > 0)
            {
                foreach (var qt in _extendedQueryTerms.Where(qt => string.Equals(qt.QueryTerms.Id, ExtendedResultElement.Section, StringComparison.OrdinalIgnoreCase) || string.Equals(qt.QueryTerms.Id, ExtendedResultElement.SectionNumber, StringComparison.OrdinalIgnoreCase)))
                {
                    qt.IsMapped = true;
                    terms.AddRange(qt.QueryTerms.Concepts.GroupBy(c => new { c.Term, c.Occur }).Select(c => new Term { Field = qt.QueryTerms.Id, Value = c.Key.Term, IsNegative = IsNegativeOccur(c.Key.Occur) }));
                }
            }
            return terms;
        }

        #endregion
    }
}
