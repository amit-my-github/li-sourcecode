export interface IFacetsResponse {
  facets: IFacetItems[];
  totalItems: number;
}

interface IFacetItems {
  id: number;
  facetName: string;
  description: string;
  solrField: string;
}
