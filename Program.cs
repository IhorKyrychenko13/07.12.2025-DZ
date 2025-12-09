namespace HotelEmployees
{
    public class Program
    {
        static void Main(string[] args)
        {
            HotelService service = new HotelService();
            Console.WriteLine(service.hotel.ToString());
            Console.WriteLine();
            Console.WriteLine("Employee By ID (1)");
            var emp = service.EmployeeById(1);
            if (emp != null)
                Console.WriteLine($"ID: {emp.id}, Name: {emp.name}, Position: {emp.position}");
            else
                Console.WriteLine("Employee not found");
            Console.WriteLine();
            Console.WriteLine("Client By ID (2)");
            var cli = service.ClientById(2);
            if (cli != null)
                Console.WriteLine($"ID: {cli.id}, Name: {cli.name}, Room: {cli.roomNumber}, Status: {cli.status}");
            else
                Console.WriteLine("Client not found");
            Console.WriteLine();
            Console.WriteLine("Employees By Name (Alex)");
            var emps = service.EmployeesByName("Alex");
            foreach (var e in emps)
                Console.WriteLine($"ID: {e.id}, Name: {e.name}, Position: {e.position}");
            Console.WriteLine();
            Console.WriteLine("Clients By Name (Piter)");
            var clis = service.ClientsByName("Piter");
            foreach (var c in clis)
                Console.WriteLine($"ID: {c.id}, Name: {c.name}, Room: {c.roomNumber}, Status: {c.status}");
            Console.WriteLine();
            Console.ReadKey();
        }
    }
}