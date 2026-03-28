/**
 * @license Copyright (c) 2003-2022, CKSource Holding sp. z o.o. All rights reserved.
 * For licensing, see https://ckeditor.com/legal/ckeditor-oss-license
 */

CKEDITOR.editorConfig = function (config) {
  // Define changes to default configuration here. For example:
  // config.language = 'fr';
  // config.uiColor = '#AADC6E';
  config.baseFloatZIndex = 102000;
  config.entities = false;
  config.resize_enabled = false;
  config.protectedSource.push(/\{\$[\s\S]*?\}/g); //Exclude placeholder - LI-4654
  config.toolbarGroups = [
    { name: 'document', groups: ['mode', 'document', 'doctools'] },
    { name: 'clipboard', groups: ['clipboard', 'undo'] },
    { name: 'editing', groups: ['find', 'selection', 'spellchecker'] },
    { name: 'forms', groups: ['Form', 'Checkbox', 'Radio', 'TextField', 'Textarea', 'Select', 'Button', 'ImageButton', 'HiddenField'] },
    '/',
    { name: 'basicstyles', groups: ['basicstyles', 'cleanup'] },
    { name: 'paragraph', groups: ['list', 'indent', 'blocks', 'align'] },
    { name: 'links', groups: ['Link', 'Unlink', 'Anchor'] },
    { name: 'insert' },
    '/',
    { name: 'styles', groups: ['Styles', 'Format', 'Font', 'FontSize'] },
    { name: 'colors', groups: ['TextColor', 'BGColor'] },
    { name: 'tools', groups: ['Maximize', 'ShowBlocks'] }
  ];
  config.removeButtons = 'ExportPdf,CopyFormatting';
  config.skin = 'li-moono';
};

CKEDITOR.config.allowedContent = true;  //Prevent auto source formating