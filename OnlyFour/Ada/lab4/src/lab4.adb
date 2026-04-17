with Ada.Text_IO; use Ada.Text_IO;
with GNAT.Semaphores; use GNAT.Semaphores;

-- OnlyFour

procedure Philosophers_holding_Slots is

   Num_Philosophers : constant := 5;
   Meals_Count      : constant := 15;

   
   Forks : array (0 .. Num_Philosophers - 1) of Counting_Semaphore (1, Default_Ceiling);
   holding_Slots : Counting_Semaphore (Num_Philosophers - 1, Default_Ceiling);

   task type Philosopher (ID : Integer);

   task body Philosopher is
      Left_Fork  : constant Integer := ID;
      Right_Fork : constant Integer := (ID + 1) mod Num_Philosophers;
   begin
      for Meal in 1 .. Meals_Count loop
         
         Put_Line ("Філософ" & Integer'Image(ID) & " розмірковує      [ітерація" & Integer'Image(Meal) & " /" & Integer'Image(Meals_Count) & " ]");

         holding_Slots.Seize;

         Forks(Left_Fork).Seize;
         Forks(Right_Fork).Seize;

         Put_Line ("Філософ" & Integer'Image(ID) & " їсть             [ітерація" & Integer'Image(Meal) & " /" & Integer'Image(Meals_Count) & " ]");

         Forks(Left_Fork).Release;
         Forks(Right_Fork).Release;
         
         holding_Slots.Release;
         
      end loop;

      Put_Line ("Філософ" & Integer'Image(ID) & " завершив усі" & Integer'Image(Meals_Count) & " прийоми їжі.");
   end Philosopher;

   P0 : Philosopher (0);
   P1 : Philosopher (1);
   P2 : Philosopher (2);
   P3 : Philosopher (3);
   P4 : Philosopher (4);

begin
   null;
end Philosophers_holding_Slots;