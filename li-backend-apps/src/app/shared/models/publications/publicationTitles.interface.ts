import { ICategories, IPublicationTitle, IRelatedPublication } from "./publicationTitle.interface";

export interface IPublicationTitles {
  publisherName: string;
  title: IPublicationTitle;
  titles: IPublicationTitle[];
  categories : ICategories[];
  titleOf: IRelatedPublication[];
  partOf:IRelatedPublication[];
}
