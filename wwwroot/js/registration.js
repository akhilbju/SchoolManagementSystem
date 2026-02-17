$(document).ready(function () {
  let index = 1;

  $("#addQualification").click(function () {
    $("#qualificationTable").append(`
            <tr>
                <td><input placeholder="Course" name="Qualifications[${index}].CourseName" /></td>
                <td><input placeholder="Year" name="Qualifications[${index}].YearOfPassing" /></td>
                <td><input placeholder="Percentage" name="Qualifications[${index}].Percentage" /></td>
                <td><input placeholder="University" name="Qualifications[${index}].University" /></td>
            </tr>
        `);
    index++;
  });

  $("#registrationForm").validate({
    rules: {
      FirstName: "required",
      Age: "required",
      DOB: "required",
      Gender: "required",
      Email: {
        required: true,
        email: true,
      },
      Phone: "required",
      Username: "required",
      Password: "required",
    },
    errorClass: "error-text",
    errorElement: "small",

    highlight: function (element) {
      $(element).addClass("input-error");
    },
    unhighlight: function (element) {
      $(element).removeClass("input-error");
    },
  });
});
