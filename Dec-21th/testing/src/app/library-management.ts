import { Service } from '@angular/core';

@Service()
export class LibraryManagement {
    books: string[] = ['Book 1', 'Book 2', 'Book 3','Book 4','Book 5']; 

    getAvailableBooks(): string[] {
        return this.books;
    }

    addBook(book: string): void {
        this.books.push(book);
    }

    borrowBook(book: string): void {
        const index = this.books.indexOf(book);
        if (index !== -1) {
            this.books.splice(index, 1);
        }
    }

    returnBooks(book: string): void {
        this.books.push(book);
    }

    isBookAvailable(book: string): boolean {
        return this.books.includes(book);
    }

}
