import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { Api } from '../api/api';
import { FestivalUploadErrorDto } from '../api/models';
import { uploadPost } from '../api/functions';
import { ApiConfiguration } from '../api/api-configuration';
import { environment } from '../../environments/environment.development';

@Component({
    selector: 'app-festival-upload',
    imports: [RouterLink],
    templateUrl: './festival-upload.html',
    styleUrl: './festival-upload.css'
})
export class FestivalUpload {
    protected readonly selectedFile = signal<File | null>(null);
    protected readonly loading = signal<boolean>(false);
    protected readonly error = signal<FestivalUploadErrorDto | null>(null);

    private readonly api = inject(Api);
    private readonly apiConfiguration = inject(ApiConfiguration);
    private readonly router = inject(Router);

    constructor() {
        this.apiConfiguration.rootUrl = environment.apiBaseUrl;
    }

    protected onFileSelected(event: Event) {
        const input = event.target as HTMLInputElement;
        const file = input.files?.item(0) ?? null;
        this.selectedFile.set(file);
        this.error.set(null);
    }

    protected async upload() {
        const file = this.selectedFile();
        if (!file) {
            this.error.set({ message: 'Please choose a .json file first.', errorCode: 'NoFileSelected' });
            return;
        }

        this.loading.set(true);
        this.error.set(null);

        try {
            const created = await this.api.invoke(uploadPost, {
                body: {
                    file
                }
            });

            await this.router.navigate(['/artists']);
        } catch (err: any) {
            const apiError = err?.error;

            if (apiError && typeof apiError === 'object' && 'errorCode' in apiError && 'message' in apiError) {
                this.error.set(apiError as FestivalUploadErrorDto);
            } else if (typeof apiError === 'string' && apiError.length > 0) {
                this.error.set({ message: apiError, errorCode: 'UnknownError' });
            } else if (typeof err?.message === 'string' && err.message.length > 0) {
                this.error.set({ message: err.message, errorCode: 'UnknownError' });
            } else {
                this.error.set({ message: 'Upload failed.', errorCode: 'UnknownError' });
            }
        } finally {
            this.loading.set(false);
        }
    }
}
