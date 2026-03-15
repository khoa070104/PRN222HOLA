using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Q1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter Book ID (or press Enter to exit): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine();
                    Console.WriteLine("Goodbye! Book tracking client is shutting down.");
                    break;
                }

                if (!int.TryParse(input, out int bookId) || bookId <= 0)
                {
                    Console.WriteLine("Invalid input! Please enter a valid Book ID (positive integer).");
                    continue;
                }

                ProcessBook(bookId);
                Console.WriteLine();
            }
        }

        private static void ProcessBook(int bookId)
        {
            try
            {
                using var client = new TcpClient();

                // kết nối sync, không dùng async/await
                client.Connect("127.0.0.1", 4000);

                using NetworkStream stream = client.GetStream();

                // gửi Book ID
                byte[] requestBytes = Encoding.UTF8.GetBytes(bookId.ToString());
                

                stream.Write(requestBytes, 0, requestBytes.Length);

                // đọc JSON trả về
                using var ms = new MemoryStream();
                byte[] buffer = new byte[1024];
                int bytesRead;

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, bytesRead);
                }

                string json = Encoding.UTF8.GetString(ms.ToArray());

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var response = JsonSerializer.Deserialize<ServerResponse>(json, options);

                if (response == null)
                {
                    Console.WriteLine("Received empty response from server.");
                    return;
                }

                // Case 1: Book không tồn tại
                if (!response.BookExists)
                {
                    Console.WriteLine($"Book with ID {bookId} does not exist.");
                    return;
                }

                // Case 2: Book tồn tại nhưng không có borrow record
                if (response.BorrowerRecords == null || response.BorrowerRecords.Count == 0)
                {
                    Console.WriteLine($"No borrower records found for Book ID {bookId}.");
                    return;
                }

                // Case 3: Có lịch sử mượn
                Console.WriteLine();
                Console.WriteLine($"=== Borrower History for Book ID: {bookId}");
                Console.WriteLine();

                foreach (var record in response.BorrowerRecords)
                {
                    Console.WriteLine($"Reader ID: {record.ReaderID}");
                    Console.WriteLine($"Full Name: {record.FullName}");
                    Console.WriteLine($"Email: {record.Email}");
                    Console.WriteLine($"Borrow Date: {record.BorrowDate:yyyy-MM-dd}");

                    string returnDateText = record.ReturnDate.HasValue
                        ? record.ReturnDate.Value.ToString("yyyy-MM-dd")
                        : "Not returned yet";

                    Console.WriteLine($"Return Date: {returnDateText}");
                    Console.WriteLine($"Status: {record.Status}");
                    Console.WriteLine();
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Book tracking server is not running. Please try again later.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}