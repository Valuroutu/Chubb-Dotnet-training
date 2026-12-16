import { Service,inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface posts{
    userId: number;
    id: number;
    title: string;
    body: string;
}
@Service()
export class PostService {
    private http = inject(HttpClient);
    private apiUrl = 'https://jsonplaceholder.typicode.com/posts';

    getPosts() {
        return this.http.get<posts[]>(this.apiUrl);
    }

    getPostById(id: number) {
        return this.http.get<posts>(`${this.apiUrl}/${id}`);
    }
    addPost(post: Omit<posts, 'id'>) {
        return this.http.post<posts>(this.apiUrl, post);
    }
    updatePost(id: number, post: posts) {
        return this.http.put<posts>(
            `${this.apiUrl}/${id}`, post
        );
    }
    patchPost(id: number, post: Partial<posts>) {
        return this.http.patch<posts>(
            `${this.apiUrl}/${id}`, post
        );
    }
    deletePost(id: number) {
        return this.http.delete(`${this.apiUrl}/${id}`);
    }

}
