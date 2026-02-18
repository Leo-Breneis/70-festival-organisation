import { Routes } from '@angular/router';
import { ArtistsList } from './artists-list/artists-list';
import { ArtistDetail } from './artist-detail/artist-detail';
import { FestivalUpload } from './festival-upload/festival-upload';

export const routes: Routes = [
    { path: 'artists', component: ArtistsList },
    { path: 'artists/upload', component: FestivalUpload },
    { path: 'artists/:id', component: ArtistDetail },
    { path: '', redirectTo: '/artists', pathMatch: 'full' },
    { path: '**', redirectTo: '/artists' }
];
