using System;
using System.Windows.Forms;

namespace ProjectPRG282.dataLayer
{
    internal class validation
    {

        /* So some comments lol, uhmm so here we had some validation done like making sure users does not try to break our system and cause errors so 
        we have added some basic ones like OIII please input something or something yk, then there is also numeric checkers aswell as range checks*/
        public bool IsEmpty(TextBox id, TextBox name, TextBox age, TextBox powers, TextBox examscore)
        {
            if (string.IsNullOrWhiteSpace(id.Text) ||
                string.IsNullOrWhiteSpace(name.Text) ||
                string.IsNullOrWhiteSpace(age.Text) ||
                string.IsNullOrWhiteSpace(powers.Text) ||
                string.IsNullOrWhiteSpace(examscore.Text))
            {
                MessageBox.Show(
                    "All fields must be filled out.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

        public bool IsNumeric(TextBox id, TextBox age, TextBox examscore)
        {
            int temp;
            if (!int.TryParse(id.Text, out temp))
            {
                MessageBox.Show(
                    "Hero ID must be a numeric value.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            if (!int.TryParse(age.Text, out temp))
            {
                MessageBox.Show(
                    "Age must be a numeric value.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            if (!int.TryParse(examscore.Text, out temp))
            {
                MessageBox.Show(
                    "Exam Score must be a numeric value.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
            return true;
        }

        public bool IsWithinRange(TextBox age, TextBox examscore)
        {
            int ageValue = int.Parse(age.Text);
            int examScoreValue = int.Parse(examscore.Text);

            if (ageValue < 10)
            {
                MessageBox.Show(
                    "Age must be between 10+.",
                    "Out of Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
                return false;
            }

            if (examScoreValue < 0 || examScoreValue > 100)
            {
                MessageBox.Show(
                    "Exam Score must be between 0 and 100.",
                    "Out of Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
                return false;
            }

            return true;
        }
    }
}
