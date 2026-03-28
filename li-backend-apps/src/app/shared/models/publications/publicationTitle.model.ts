import { IPublicationTitle } from "./publicationTitle.interface";

export class PublicationTitle implements IPublicationTitle {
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
  type: string;
  publicationTitles!: string;
  accesCodeId?: number;
  isExcludeFromAllInSubscription?: boolean;
  isDisplayOnAccessRightsPage?: boolean;
  activeOptions!: string;
  isbn?: string;
  externalCodes?: string[];
  metaFilterTypeOptions!: string;
  thesaurusSynonyms?: string[];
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
  
  constructor(
    name: string,
    dateCreated: string,
    dateModified: string,
    notes: string,
    status: string,
    id: number,
    displayCode: string,
    externalCode: string,
    usage: number,
    accessCode: string,
    type: string,
    thesaurusSynonyms :string[],
  ) {
    this.name = name;
    this.dateCreated = dateCreated;
    this.dateModified = dateModified;
    this.notes = notes;
    this.status = status;
    this.id = id;
    this.displayCode = displayCode;
    this.externalCode = externalCode;
    this.usage = usage;
    this.accessCode = accessCode;
    this.type = type;
    this.thesaurusSynonyms = thesaurusSynonyms;
  }
}
