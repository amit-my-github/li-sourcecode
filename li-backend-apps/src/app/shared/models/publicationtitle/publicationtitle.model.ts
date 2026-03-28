export interface PublicationTitleList {
  publicationTitle: PublicationTitle[];
  totalItems:number;
}

export class PublicationTitle{
  id!: number;
  publicationTitles!: string;
  type!: string;
  displayCode!: string;
  accessCodes?: string;
  isExcludeFromAllInSubscription?: boolean;
  isDisplayOnAccessRightsPage?: boolean;
  activeOptions!: string;
  isbn?: string;
  externalCodes?: string[];
  metaFilterTypeOptions!: string;
  thesaurus?: string[];
  monitorLimit!: number;
  isTitleIsReferenceGuide?: boolean;
  overAllTitle?: string;
  sortingPriority?: string
  feedUrl?: string;
  contentsUrl?: string;
  inSourcePage?: boolean;
  publicationStart?: string;
  embargoDate?: string;
  publicationEnd?: string;
  publicationAvailabilityInBasicService?: string;
  publicationAvailability?: string;
  publicationOrderInformation?: string;
  publicationSpecicalFeatures?: string;
  publicationDescription?: string;
  contentManagerNotes?: string;
  typeInReference?:boolean;
  createdDate!: string;
  lastModified!: string;
}