import { Component,inject, signal} from '@angular/core';
import { posts, PostService } from '../post-service';

@Component({
  imports: [],
  selector: 'app-post-management',
  styleUrl: './post-management.css',
  templateUrl: './post-management.html',
})
export class PostManagement {

  postService=inject(PostService);
  posts=signal<posts[]>([]);
  message=signal('');

  fetchPosts() {
    this.postService.getPosts().subscribe({
      next: (data) => { this.posts.set(data); console.log(data); },
      error: (err) => this.message.set(`Error: ${err.message}`),
      complete: () => this.message.set('Fetch complete')
    });
  }
  fetchPostById(id: number) {
    this.postService.getPostById(id).subscribe({
      next: (data) => {this.posts.set([data]); console.log(data); },
      error: (err) => this.message.set(`Error: ${err.message}`),
      complete: () => this.message.set('Fetch complete')
    });
  }
  addPost() {
    let newpost= {
      userId: 17,
      title: 'New Post',
      body: 'This is a new post'
    };
    this.postService.addPost(newpost).subscribe({

      next: data => {

        console.log('Created:', data);

        this.posts.update(oldPosts => [
          ...oldPosts.filter(p => p.id !== data.id),
          data
        ]);

        this.message.set('Post created successfully');

      },

      error: err => console.log(err)

    });

  }
  updatePost(id: number) {
    let updatedPost = {
      userId: 17,
      id: id,
      title: 'Updated Post',
      body: 'This is an updated post'
    };
    this.postService.updatePost(id, updatedPost).subscribe({
      next: data => {
        console.log('Updated:', data);
        this.posts.update(oldPosts => [
          ...oldPosts.filter(p => p.id !== data.id),
          data
        ]);
        this.message.set('Post updated successfully');
      },
      error: err => console.log(err)
    });
  }
  deletePost(id: number) {
    this.postService.deletePost(id).subscribe({
      next: () => {
        this.posts.update(oldPosts => oldPosts.filter(p => p.id !== id));
        this.message.set('Post deleted successfully');
      },
      error: err => console.log(err)
    });
  }
  


}
