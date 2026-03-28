/*jslint  browser: true, white: true, plusplus: true */
/*global $, countries */

$(function () {
    'use strict';

    // Initialize ajax autocomplete:
    $('#autocomplete-inputbox').autocomplete({
        // serviceUrl: '/autosuggest/service/url',
        lookup: 
        [
            { value: 'Onrechtmatig', data: { } },
            { value: 'Onrechtmatig handelen', data: { } },
            { value: 'Onrechtmatig gedragen', data: { } },
            { value: 'Onrechtmatig bewijs', data: { } },
            { value: 'Onrechtmatig verkregen bewijs', data: {  } },
            { value: 'Onrechtmatige daad van gemeente-arrest', data: { } },
            { value: 'Onrechtmatige daad van gemeente', data: { } },
            { value: 'Onrechtmatige daad in groepsverband', data: { group: 'Brontitel' } },
            { value: 'Onrechtmatige daad: aansprakelijkheid voor personen', data: { group: 'Brontitel' } },
            { value: 'Onrechtmatige daad: aansprakelijkheid voor zaken', data: { group: 'Brontitel' } },
            { value: 'Onrechtmatige daad: algemene bepalingen', data: { group: 'Brontitel' } },
            { value: 'Wet nadeelcompensatie en schadevergoeding bij onrechtmatige besluiten', data: { group: 'Wet' } },
            { value: 'Wet conflictenrecht onrechtmatige daad', data: { group: 'Wet' } },
            { value: 'Uitvoeringswet UNESCO-verdrag 1970 inzake onrechtmatige invoer, uitvoer of eigendomsoverdracht van cultuurgoederen', data: { group: 'Wet' } },
            { value: 'Overeenkomst inzake de middelen om de onrechtmatige invoer, uitvoer en eigendomsoverdracht van culturele goederen te verbieden en te verhinderen', data: { group: 'Wet' } },
            { value: 'Ten onrechte ontvangen looninkomsten', data: { group: 'Wet' } },
            { value: 'Inkomstenbelasting, ten onrechte ontvangen looninkomsten en terecht ontvangen looninkomsten die terugbetaald moeten worden', data: { group: 'Wet' } },
            { value: 'Onrechtmatige daad', data: { group: 'Wetsartikel' } },
            { value: 'Inhaal ten onrechte genoten voordeel innovatiebox', data: { group: 'Wetsartikel' } },
            { value: 'Rechterlijke bevoegdheid onrechtmatige daad', data: { group: 'Wetsartikel' } },
            { value: 'Ten onrechte niet ingehouden loon- en kansspelbelasting', data: { group: 'Wetsartikel' } },
            { value: 'Erfgoedwet - Artikel 6.3 - Verbod binnenbrengen onrechtmatig', data: { group: 'Wetsartikel' } },
            { value: 'Uitvoeringswet Algemene verordening gegevensbescherming', data: { group: 'Wetsartikel' } },
            { value: 'Bestuurdersaansprakelijkheid uit onrechtmatige daad', data: { group: 'Wetsartikel' } }
        ],
        lookupFilter: function(suggestion, originalQuery, queryLowerCase) {
            var re = new RegExp('\\b' + $.Autocomplete.utils.escapeRegExChars(queryLowerCase), 'gi');
            return re.test(suggestion.value);
        },
        onSelect: function(suggestion) {
            $('#selction-ajax').html('You selected: ' + suggestion.value + ', ' + suggestion.data);
        },
        onHint: function (hint) {
            $('#autocomplete-inputbox-x').val(hint);
        },
        onInvalidateSelection: function() {
            $('#selction-ajax').html('You selected: none');
        },
        groupBy: 'group' 
    });
});