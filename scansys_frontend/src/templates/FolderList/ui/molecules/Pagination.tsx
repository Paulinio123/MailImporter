"use client";
import ReactPaginate from "react-paginate";

interface PaginationProps {
  currentPage: number;
  hasNextPage: boolean;
  isFetching?: boolean;
  onPageChange: (page: number) => void;
}

export const Pagination = ({ 
  currentPage, 
  hasNextPage, 
  isFetching = false,
  onPageChange 
}: PaginationProps) => {
  return (
    <div className={`mt-6 flex justify-end ${isFetching ? 'opacity-50 pointer-events-none' : ''}`}>
      <ReactPaginate
        previousLabel={
          <span className="flex items-center text-gray-800 gap-1">
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
            </svg>
            Previous
          </span>
        }
        nextLabel={
          <span className="flex items-center text-gray-800 gap-1">
            Next
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
            </svg>
          </span>
        }
        breakLabel="..."
        breakClassName="px-3 py-2 text-gray-500"
        pageCount={hasNextPage ? currentPage + 1 : currentPage}
        marginPagesDisplayed={1}
        pageRangeDisplayed={3}
        onPageChange={(selectedItem: { selected: number }) => {
          const newPage = selectedItem.selected + 1; // react-paginate is 0-indexed
          
          // Prevent going to next page if it doesn't exist
          if (newPage > currentPage && !hasNextPage) {
            console.warn('Cannot go to next page - no more pages available');
            return; // Don't call onPageChange if trying to go to non-existent next page
          }
          
          // Prevent going to page less than 1
          if (newPage < 1) {
            return;
          }
          
          // Prevent going to previous page if already on page 1
          if (newPage < currentPage && currentPage === 1) {
            return;
          }
          
          onPageChange(newPage);
        }}
        forcePage={currentPage - 1} // react-paginate is 0-indexed
        containerClassName="flex items-center gap-1"
        pageClassName="px-3 py-2 rounded-lg text-sm font-medium text-gray-700 hover:bg-gray-200 transition-colors cursor-pointer"
        pageLinkClassName="block"
        activeClassName="bg-blue-900 text-white hover:bg-blue-700"
        previousClassName={`px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
          currentPage === 1
            ? 'text-gray-300 cursor-not-allowed'
            : 'text-gray-800 hover:bg-gray-900 cursor-pointer'
        }`}
        nextClassName={`px-4 py-2 rounded-lg text-sm font-medium transition-colors ${
          !hasNextPage
            ? 'text-gray-300 cursor-not-allowed'
            : 'text-gray-700 hover:bg-gray-100 cursor-pointer'
        }`}
        disabledClassName="opacity-50 cursor-not-allowed"
        renderOnZeroPageCount={null}
      />
    </div>
  );
};

