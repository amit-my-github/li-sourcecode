import { PublicationTitles } from "./publicationTitles.model";

export interface IPublicationResponse {
  publicationTitles: PublicationTitles[];
  totalItems: number;
}
