#Search 
#الفرق اللي بين struct ,class ,record

## الclass دا مكون مهم جدا في c# لانه بمثابة blue print بنستخدمه علشان نعمل refernce type جديد 
##مثال : public class Employee{string name;int age} في الحاله دي بقي عندي قالب اقدر انشئ منه العديد من النسخ ومش كدا وبس دا انت تقدر تستخدمه ك data type -> مثال : Employee[] items; , طبعا بيدعم الوراثه المعقده ويمكن استخدامه ك mutiable and immutiable -> بمعني انك تحدد البيانات لمره واحده عند الانشاء او لا .

##ال struct شبيه جدا بال class ولكن دا value type يعني بيتخزن في ال stack اما الكلاس بيتخزن في ال heap ودول مناطق في ال memory 
##ال struct له constructor افتراضي ولا يمكن التعديل عليه اما class يمكن التعديل عليه وال struct اسرع لانه يخزن في ال stack 
##يفضل استخدامه للأشياء البسيطه اما ال class للأشياء الاكثر تعقيدا 

##ال record هو شبيه بال class و ال struct ويستخدم بناءا علي الClass  او ال struct 
##ممكن تكتب record class , record struct عند الانشاء
##اهم شئ ممكن نعرفه عنه هو انه immutable و ان لما بنيجي نقارن 2 record بيحتووا علي نفس الداتا بيتم بشكل مباشر من غير ما نعدل علي == operator او Equal().
#هناك الكثير من الاشياء والملاحطات ولكن هذا ماتوصلت اليه الان.

#Mostfa Gad
