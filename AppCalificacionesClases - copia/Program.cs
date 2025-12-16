int examAssignments = 5;
// initialize variables - graded assignments 
var students = new Dictionary<string, int[]>
{
    {"Sophia",[90, 86, 87, 98, 100, 94, 90]},
    {"Andrew",[92, 89, 81, 96, 90, 89]},
    {"Emma",[90, 85, 87, 98, 68, 89, 89, 89]},
    {"Logan",[90, 95, 87, 88, 96, 96]},
    {"Becky",[92, 91, 0, 91, 92, 92, 92]},
    {"Chris",[84, 86, 88, 90, 92, 94, 96, 98]},
    {"Eric",[80, 90, 100, 80, 90, 100, 80, 90]},
    {"Gregor",[100, 100, 100, 100, 100, 100,100]}
};
var letterGrade = new Dictionary<string, int[]>
{
    {"A+",[97,100]},
    {"A",[93,97]},
    {"A-",[90,93]},
    {"B+",[87,90]},
    {"B",[83,87]},
    {"B-",[80,83]},
    {"C+",[77,80]},
    {"C",[73,77]},
    {"C-",[70,73]},
    {"D+",[67,70]},
    {"D",[63,68]},
    {"D-",[60,63]},
    {"F",[0,60]},
};
foreach (var student in students)
{
    int sumAssigmentScores = 0;
    int currentScore = 0;
    foreach (var score in student.Value)
    {
        sumAssigmentScores++;
        if (sumAssigmentScores <= examAssignments)
        {
            currentScore += score;
        }
        else
        {
            currentScore += score/10;
        }
    }
    double finalGrade = (double)currentScore / examAssignments;
    string letterFinalGrade = "";
    foreach (var letter in letterGrade)
    {
        if (finalGrade >= 100)
        {
            letterFinalGrade = "A++";
            break;
        }
        else if (finalGrade < 0)
        {
            letterFinalGrade = "F-";
            break;
        }
        else if (letter.Value[0] <= finalGrade && letter.Value[1] > finalGrade)
        {
            letterFinalGrade = letter.Key;
            break;
        }
    }

    Console.WriteLine($"{student.Key}:\t\t {finalGrade} \t{letterFinalGrade}");
}
