import { Injectable } from "@angular/core";
import { SeriesList } from "src/app/shared/models/series/series.model";
import { BaseapiService } from "../../base";
import { environment } from "src/environments/environment";
import { Observable } from "rxjs";

@Injectable({
    providedIn: 'root',
})

export class SeriesService extends BaseapiService<SeriesList> {
    constructor() {
        super({ baseUrl: environment.apiBaseUrl, endpoint: 'series' });
    }

    getAllSeries(params: any): Observable<SeriesList> {
        return this.getJson<SeriesList>(params);
    }
}  