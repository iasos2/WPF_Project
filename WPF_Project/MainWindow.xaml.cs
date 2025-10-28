using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_Project
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Person> PeopleLists { get; set; } = new ObservableCollection<Person>(); // 선언 및 초기화
        // ObservableCollection =  WPF 바인딩에서 데이터 변경시 UI에 자동으로 반영되는 컬렉션
        // new ObservableCollection<Person>() = 초기화로 디버깅 시 빈 리스트로 준비함
        public MainWindow()
        {
            InitializeComponent();
            DataContext = this; // 이 창을 데이터 소스로 설정
                                
        }

        private void Button_Create_Click(object sender, RoutedEventArgs e) // 생성
        {
            if (!ValidateInput()) return;  // 입력값 검증
            if (IsDuplicate()) return;     // 중복 검증

            // 정상 입력 시 PeopleLists에 추가
            PeopleLists.Add(new Person
            {
                Name = Name_txt.Text,
                Address = Address_txt.Text,
                Phone = Phone_txt.Text
            });

            // 입력 완료 후 모든 텍스트 박스 초기화
            Name_txt.Clear();
            Address_txt.Clear();
            Phone_txt.Clear();
            return; 

        }

        private void Button_Update_Click(object sender, RoutedEventArgs e) // 수정
        {
            var selectedPerson = PeopleDataGrid.SelectedItem as Person;  // 텍스트 박스에 선택한 사람의 정보를 다시 불러옴

            if (selectedPerson == null) // 항목 선택 안했을 때
            {
                MessageBox.Show("수정하실 항목을 선택해주세요.", "수정 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                // 완료 후 텍스트 박스 초기화
                Name_txt.Clear();
                Address_txt.Clear();
                Phone_txt.Clear();
                return;
            }
            
            var result = MessageBox.Show($"{selectedPerson.Name}님의 정보를 수정하시겠습니까?", "수정 확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

            // 수정하겠다고 하면
            if (result == MessageBoxResult.Yes)
            {
                selectedPerson.Name = Name_txt.Text;  // 실제 수정 
                selectedPerson.Address = Address_txt.Text;
                selectedPerson.Phone = Phone_txt.Text;

                PeopleDataGrid.Items.Refresh(); // 수동갱신

                // 올바르게 수정한 후 수정버튼을 다시 누르면
                MessageBox.Show("정보가 수정되었습니다.", "수정 완료", MessageBoxButton.OK, MessageBoxImage.Information);

                Name_txt.Clear();
                Address_txt.Clear();
                Phone_txt.Clear();
                return;
            }

        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e) // 삭제
        {
            var selectedPerson = PeopleDataGrid.SelectedItem as Person;

            if (selectedPerson == null) // 항목 선택 안했을 때
            {
                MessageBox.Show("삭제하실 항목을 선택해주세요.", "삭제 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            if (selectedPerson != null) // 선택된 사람이 있을 때
            {
                
                var result = MessageBox.Show($"{selectedPerson.Name}님의 정보를 삭제하겠습니까?", "삭제 확인", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes) 
                {
                    PeopleLists.Remove(selectedPerson); 
                    MessageBox.Show("삭제 완료", "삭제 확인", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                Name_txt.Clear();
                Address_txt.Clear();
                Phone_txt.Clear();
                return;

            }

        }
        private bool IsDuplicate() // 중복 검사 메서드
        {
            if (PeopleLists.Any(p => p.Name.Equals(Name_txt.Text)))
            {
                MessageBox.Show("이미 존재하는 이름입니다.", "생성 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }

            if (PeopleLists.Any(p => p.Phone == Phone_txt.Text))
            {
                MessageBox.Show("이미 사용 중인 전화번호입니다.", "생성 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                return true;
            }

            return false;
        }

        private bool ValidateInput() // 입력 검증 메서드
        {
            //  모든 텍스트 박스 공백(스페이스, 탭, 개행)까지 포함해서 금지
            if (string.IsNullOrWhiteSpace(Name_txt.Text) || string.IsNullOrWhiteSpace(Address_txt.Text) || string.IsNullOrWhiteSpace(Phone_txt.Text))
            {
                MessageBox.Show("빈 칸 없이 모든 정보를 입력해주세요.", "생성 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 이름 한글만 2~5글자
            if (!Regex.IsMatch(Name_txt.Text, @"^[가-힣]{2,5}$"))
            {
                MessageBox.Show("이름은 최소 2글자부터 최대 5글자까지 한글만 가능합니다.", "생성 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 주소
            if (!Regex.IsMatch(Address_txt.Text, @"^[가-힣a-zA-Z\-].*"))
            {
                MessageBox.Show("올바른 주소를 입력해주세요.", "생성 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // 전화번호 숫자만 8~15자리
            if (!Regex.IsMatch(Phone_txt.Text, @"^\d{8,15}$"))
            {
                MessageBox.Show("전화번호는 최소 8개부터 최대 15개의 숫자만 입력 가능합니다.", "생성 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void PeopleDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)  // 더블 클릭
        {
            var selectedPerson = PeopleDataGrid.SelectedItem as Person;

            if (selectedPerson != null)
            { 
                Name_txt.Text = selectedPerson.Name;
                Address_txt.Text = selectedPerson.Address;
                Phone_txt.Text = selectedPerson.Phone;
               
                PeopleDataGrid.Focus();
            }
        }

        private void PeopleDataGrid_PreviewKeyDown(object sender, KeyEventArgs e) // 삭제 키 작용
        {
            if (e.Key == Key.Delete)
            {
                Button_Delete_Click(sender, e);
                e.Handled = true;  // 이벤트 전파 중단
            }
        }
       
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e) // 생성 키 작용
        {
            if (e.Key == Key.Enter)
            {
                Button_Create_Click(sender, e); 
                e.Handled = true; // 이벤트 전파 중단
            }
        }
        private void TextBox_Name(object sender, TextChangedEventArgs e)
        {

        }
        private void TextBox_Address(object sender, TextChangedEventArgs e)
        {

        }
        private void TextBox_Phone(object sender, TextChangedEventArgs e)
        {

        }

    }
}