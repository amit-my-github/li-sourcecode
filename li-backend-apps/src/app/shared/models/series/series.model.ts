export interface ISeries {
  id: number;
  series: string;
  publisher: string;
  sortingPriority: number;
}

export interface SeriesList {
  seriesItems: ISeries[];
  totalItems: number;
}