import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import { Api } from '../api/api';
import { DatePipe } from '@angular/common';

@Component({
    selector: 'app-artist-detail',
    imports: [RouterLink, DatePipe],
    templateUrl: './artist-detail.html',
    styleUrl: './artist-detail.css'
})
export class ArtistDetail implements OnInit {
    private readonly api = inject(Api);

    public ngOnInit(): void {
    }
}
