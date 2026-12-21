import { TestBed } from '@angular/core/testing';
import { LibraryManagement } from './library-management';

describe('LibraryManagement', () => {
  let service: LibraryManagement;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LibraryManagement);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
  it('initial book count', () => {
    let result = service.getAvailableBooks();
    expect(result.length).toBe(5);
  });
  it('should add a book', () => {
    service.addBook('Book 6');
    let result = service.getAvailableBooks();
    expect(result.length).toBe(6);
  });
  it('borrow a book', () => {
    service.borrowBook('Book 1');
    let result = service.getAvailableBooks();
    expect(result.length).toBe(4);
  });
  it('borrow a book that is not available', () => {
    service.borrowBook('Book 10');
    let result = service.getAvailableBooks();
    expect(result.length).toBe(5);
  });
  it('should return true if book is available', () => {
    let result = service.isBookAvailable('Book 2');
    expect(result).toBe(true);
  });
  it('should return false if book is not available', () => {
    let result = service.isBookAvailable('Book 10');
    expect(result).toBe(false);
  });
  it('should return the correct book count after returning a book', () => {
    service.returnBooks('Book 1');
    let result = service.getAvailableBooks();
    expect(result.length).toBe(6);
  });
});
