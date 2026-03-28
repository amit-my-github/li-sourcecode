import { IPublicationTitles } from "./publicationTitles.interface";
import { PublicationTitle } from "./publicationTitle.model";
import { ICategories, IRelatedPublication } from "./publicationTitle.interface";

export class PublicationTitles implements IPublicationTitles {
  publisherName: string;
  title: PublicationTitle;
  titles: PublicationTitle[];
  categories: ICategories[];
  titleOf: IRelatedPublication[];
  partOf: IRelatedPublication[];

  constructor(publisherName: string, titles: PublicationTitle[], title: PublicationTitle, categories: ICategories[], titleOf: IRelatedPublication[], partOf: IRelatedPublication[]) {
    this.publisherName = publisherName;
    this.title = title;
    this.titles = titles;
    this.categories = categories;
    this.titleOf = titleOf;
    this.partOf = partOf;
  }
}
