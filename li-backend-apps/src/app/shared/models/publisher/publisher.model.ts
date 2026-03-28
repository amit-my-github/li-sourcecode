import { IPublisher } from './publisher.inteface';

export class Publisher implements IPublisher {
  name: string;
  dateCreated: string;
  lastModified: string;
  notes: string;
  status: string;
  id: number;

  constructor(
    name: string,
    dateCreated: string,
    lastModified: string,
    notes: string,
    status: string,
    id: number
  ) {
    this.name = name;
    this.dateCreated = dateCreated;
    this.lastModified = lastModified;
    this.notes = notes;
    this.status = status;
    this.id = id;
  }
}
