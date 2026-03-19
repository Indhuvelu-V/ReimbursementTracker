

//using ReimbursementTrackerApp.Models.Common;
//using ReimbursementTrackerApp.Models.DTOs;
//using ReimbursementTrackerApp.Models.Enums;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace ReimbursementTrackerApp.Interfaces
//{
//    public interface IExpenseService
//    {



//        Task<CreateExpenseResponseDto?> GetExpenseById(string expenseId, string userId, string role);



//        Task<PagedResponse<CreateExpenseResponseDto>> GetAllExpenses(
//           string userId,
//           string role,
//           PaginationParams paginationParams
//       );

//            Task<(bool IsSuccess, string Message, CreateExpenseResponseDto? Expense)>
//                UpdateExpenseSafe(string expenseId, CreateExpenseRequestDto dto, string userId, string userName, string role);


//            Task<CreateExpenseResponseDto?> CreateExpense(CreateExpenseRequestDto request, string userId, string userName);

//            Task<CreateExpenseResponseDto?> SubmitExpense(string expenseId, string userName);



//        Task<(bool IsSuccess, string Message, CreateExpenseResponseDto? Expense)>
//            DeleteExpenseSafe(string expenseId, string userId, string userName, string role);


//    }
//}

using ReimbursementTrackerApp.Models.Common;
using ReimbursementTrackerApp.Models.DTOs;
using System.Threading.Tasks;

namespace ReimbursementTrackerApp.Interfaces
{
    public interface IExpenseService
    {
        Task<CreateExpenseResponseDto?> GetExpenseById(string expenseId);

        Task<PagedResponse<CreateExpenseResponseDto>> GetAllExpenses(
            PaginationParams paginationParams
        );

        Task<(bool IsSuccess, string Message, CreateExpenseResponseDto? Expense)>
            UpdateExpenseSafe(string expenseId, CreateExpenseRequestDto dto);

        Task<CreateExpenseResponseDto?> CreateExpense(CreateExpenseRequestDto request);

        Task<List<CreateExpenseResponseDto>> GetMyExpenses();



        Task<CreateExpenseResponseDto?> SubmitExpense(string expenseId);

        Task<(bool IsSuccess, string Message, CreateExpenseResponseDto? Expense)>
            DeleteExpenseSafe(string expenseId);
    }
}