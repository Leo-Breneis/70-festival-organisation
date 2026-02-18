import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Artist } from '../api/models';

import { Api } from '../api/api';
import { artistsGet } from '../api/functions';
import { ApiConfiguration } from '../api/api-configuration';
import { environment } from '../../environments/environment.development';

@Component({
    selector: 'app-artists-list',
    imports: [RouterLink],
    templateUrl: './artists-list.html',
    styleUrl: './artists-list.css'
})
export class ArtistsList {
    private readonly api = inject(Api);
    private readonly apiConfiguration = inject(ApiConfiguration);

    public readonly artists = signal<Artist[]>([]);

    constructor() {
        this.apiConfiguration.rootUrl = environment.apiBaseUrl;
    }

    async ngOnInit() {
        this.artists.set(await this.api.invoke(artistsGet, {}));
    }
}
