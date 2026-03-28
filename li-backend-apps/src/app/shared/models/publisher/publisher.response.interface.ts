import { Publisher } from './publisher.model';
export interface IPublisherResponse {
  publishers: Publisher[];
  totalItems: number;
}
