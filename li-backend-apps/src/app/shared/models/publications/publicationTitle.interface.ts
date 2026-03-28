export interface IPublicationTitle {
  name: string;
  dateCreated: string;
  dateModified: string;
  notes: string;
  status: string;
  id: number;
  displayCode: string;
  externalCode: string;
  usage: number;
  accessCode: string;
  thesaurusSynonyms?: string[];
  type: string;
}

export interface ICategories {
  categoryId: number;
  lawArea: string;
}

export interface IRelatedPublication {
  publicationtitlesId: number;
  displayCode: string;
  type: string;
  accessCode: string;
}