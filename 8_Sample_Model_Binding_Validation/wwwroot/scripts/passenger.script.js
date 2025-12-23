const image = document.getElementById("image");
const addImage = document.getElementById("add-image");
const removeImage = document.getElementById("remove-image");
const inputFile = document.getElementById("input-file");
const validationMessage = document.getElementById('file-validation-message');

addImage.addEventListener('click', () => {
	inputFile.click();
});

inputFile.addEventListener("change", (e) => {
	if (e.target.files) {
		const file = e.target.files[0];
		let reader = new FileReader();
		reader.onload = function (event) {
			image.setAttribute('src', event.target.result);
		};

		reader.readAsDataURL(file);
		image.style.display = 'block';
		setTimeout(() => {
			image.style.opacity = '1.0';
		}, 100);
		validationMessage.style.display = "none";
	}
});

if (removeImage) {
	removeImage.addEventListener('click', () => {
		image.style.opacity = '0.0';
		setTimeout(() => {
			image.style.display = 'none';
		}, 500);
		inputFile.value = '';
	});
}

const defaultImage = document.getElementById('default-image');
document.getElementById('load-default-image')
	.addEventListener('click', () => {
		image.style.opacity = '0.0';

		setTimeout(() => {
			image.setAttribute('src', defaultImage.value);
			image.style.opacity = '1.0';
		}, 500);
	});

document.addEventListener('DOMContentLoaded', () => {
	if (image.getAttribute('src')) {
		image.style.display = 'block';

		setTimeout(() => {
			image.style.opacity = '1.0';
		}, 500);
	}
})

const form = document.querySelector('form');
const maxSize = 5 * 1024 * 1024;
const allwedTypes = ['.jpg', '.jpeg', '.png'];

form.addEventListener('submit', (e) => {
	const file = inputFile.files[0];
	const name = e.target.getAttribute('name');
	if (name === 'add') {
		if (!file) {
			validationMessage.innerText = 'تصویر مسافر انتخاب نشده است';
			validationMessage.style.display = 'block';
			e.preventDefault();
			return;
		}
		validateFile();
	}
	else if (name === 'edit' && file) {
		validateFile();
	}
});

function validateFile(file) {
	const fileName = file.name.toLowerCase();
	if (file.size > maxSize) {
		validationMessage.innerText = 'حجم فایل انتخابی نباید بیشتر از 5 مگابایت باشد';
		validationMessage.style.display = 'block';
		e.preventDefault();
	}
	else if (!allwedTypes.some(ext => fileName.endsWith(ext))) {
		validationMessage.innerText = 'فرمت فایل انتخابی نامعتبر می باشد';
		validationMessage.style.display = 'block';
		e.preventDefault();
	}
}