using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Media.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace QuizApplication_Rebeca
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private List<QuestionBankDataSource> QnBank;
        private int currentQuestionIndex = 0;
        private int score ;

        private DispatcherTimer timer;
        private int timeleft;



        public MainPage()
        {
            this.InitializeComponent();

            loadmyQuestionstothedatasource();
            setmyQuestionstoconnecttoUI();
        }

        private void loadmyQuestionstothedatasource()
        {
            QnBank = new List<QuestionBankDataSource>()
            {
                new QuestionBankDataSource
                {
                    QuestionTextsource = "What is the staple Food of Baganda?",
                    Option1source = "Nang Nang",
                    Option2source = "Matooke",
                    Option3source = "Rice",
                    Option4source = "Posho",
                    CorrectAnswerIndexsource = 2
                },

                new QuestionBankDataSource
                {
                    QuestionTextsource = "What is the first person earth?",
                    Option1source = "Pearl",
                    Option2source = "Mary",
                    Option3source = "Ninsiima",
                    Option4source = "Adam",
                    CorrectAnswerIndexsource = 4
                },

                new QuestionBankDataSource
                {
                    QuestionTextsource = "Who was was Adam and Eve's child?",
                    Option1source = "Cain",
                    Option2source = "Eve",
                    Option3source = "Abel",
                    Option4source = "Isaac",
                    CorrectAnswerIndexsource = 3
                },

                new QuestionBankDataSource
                {
                    QuestionTextsource = "Where did they Live ?",
                    Option1source = "Eden",
                    Option2source = "Israel",
                    Option3source = "Babylon",
                    Option4source = "Canada",
                    CorrectAnswerIndexsource = 1
                },

            };

          }

          

        private void setmyQuestionstoconnecttoUI()
        {
            //check if there are questions in the question bank to display
            if (currentQuestionIndex < QnBank.Count)
            {
                //get the current question from the question bank
                var currentQuestion = QnBank[currentQuestionIndex];
                //set the question text and options to the UI elements
                QuestionTextBlock.Text = currentQuestion.QuestionTextsource;
                Option1RadioButton.Content = currentQuestion.Option1source;
                Option2RadioButton.Content = currentQuestion.Option2source;
                Option3RadioButton.Content = currentQuestion.Option3source;
                Option4RadioButton.Content = currentQuestion.Option4source;

                timeleft = 10; // Set the time limit for each question (e.g., 10 seconds)
                timer=new DispatcherTimer();
                //Set the timer tick even handler interval to 1 second
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += Timer_Tick;
                timer.Start();
                 

            }
            else
            {
                //if there are no more questions, display the final score
                QuestionTextBlock.Text = "Man! Quiz Completed!";
                Option1RadioButton.Visibility = Visibility.Collapsed;
                Option2RadioButton.Visibility = Visibility.Collapsed;
                Option3RadioButton.Visibility = Visibility.Collapsed;
                Option4RadioButton.Visibility = Visibility.Collapsed;

                SubmitButton.Visibility = Visibility.Collapsed;

                ScoreTextBlock.Text= $"Your final score is {score}/{QnBank.Count}.";
            }
        }

        private void Timer_Tick(object sender, object e)
        {
           timeleft--;
            txttimerbox.Text = $"Time Left: {timeleft} seconds";
            if (timeleft <= 0)
            {
                timer.Stop();
                currentQuestionIndex++;
                setmyQuestionstoconnecttoUI();
            }
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if(Option1RadioButton.IsChecked==false &&
                Option2RadioButton.IsChecked==false &&
                Option3RadioButton.IsChecked==false &&
                Option4RadioButton.IsChecked==false)
            {
                return; // No option selected, do nothing
            }
            var currentQuestion = QnBank[currentQuestionIndex];
            var CorrectAnswer = currentQuestion.CorrectAnswerIndexsource;
            if (Option1RadioButton.IsChecked == true && CorrectAnswer == 1 ||
                Option2RadioButton.IsChecked == true && CorrectAnswer == 2 ||
                Option3RadioButton.IsChecked == true && CorrectAnswer == 3 ||
                Option4RadioButton.IsChecked == true && CorrectAnswer == 4)
            {
                score++;
                ResultTextBlock.Text = "Your Answer is Correct!";
                timer.Stop();
            }
            else
            {
                ResultTextBlock.Text = "Sorry,Your Answer is Wrong!";
                timer.Stop();
            }
            currentQuestionIndex++;
            setmyQuestionstoconnecttoUI();
        }
    }
}
