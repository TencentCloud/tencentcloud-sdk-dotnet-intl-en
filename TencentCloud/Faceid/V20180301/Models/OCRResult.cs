/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class OCRResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Whether the identity authentication or OCR process is successful.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPass")]
        public bool? IsPass{ get; set; }

        /// <summary>
        /// <p>Base64 of the front image of the identity document</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardImageBase64")]
        public string CardImageBase64{ get; set; }

        /// <summary>
        /// <p>ID document recognition result</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardInfo")]
        [System.Obsolete]
        public CardInfo CardInfo{ get; set; }

        /// <summary>
        /// <p>ID document recognition result (when CheckMode value is 4, the OriginalCardInfo field is returned; in other scenarios, the current field is returned)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NormalCardInfo")]
        public NormalCardInfo NormalCardInfo{ get; set; }

        /// <summary>
        /// <p>Request id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }

        /// <summary>
        /// <p>Base64 of the front cropped image of the identity document</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardCutImageBase64")]
        public string CardCutImageBase64{ get; set; }

        /// <summary>
        /// <p>Base64 of the edge-cropped image of the back of an identity document</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardBackCutImageBase64")]
        public string CardBackCutImageBase64{ get; set; }

        /// <summary>
        /// <p>Alarm code</p><p>Enumeration value:</p><ul><li>-9101: alarm for incomplete document border</li><li>-9102: alarm for document photocopy</li><li>-9103: alarm for document rephotographing</li><li>-9104: document PS alarm</li><li>-9107: document reflective alarm</li><li>-9108: alarm for blurry document</li><li>-9109: alarm capability not enabled</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarnCardInfos")]
        public long?[] WarnCardInfos{ get; set; }

        /// <summary>
        /// <p>Original document recognition information (when CheckMode value is 4, the current field will be returned)</p>
        /// 1.HKIDCard: Hong Kong (China) ID Card
        /// - CnName: Chinese name
        /// - EnName: English name
        /// - Sex: Gender
        /// - Birthday: Date of birth
        /// - IdNum: ID card number
        /// - TelexCode: Telegraph code corresponding to the Chinese name
        /// - Permanent: Type of permanent resident ID card. 0: non-permanent; 1: permanent; -1: unknown.
        /// - Symbol: Document symbol printed below the date of birth, e.g. "***AZ"
        /// - FirstIssueDate: Date of first issue
        /// - CurrentIssueDate: Date of most recent issue
        /// - WindowEmbeddedText: Text embedded in the transparent window of the card
        /// - HKIDVersion: Hong Kong ID card version
        /// - HeadImage: Large portrait image on the left side of the card
        /// - SmallHeadImage: Small portrait image on the right side of the card
        /// - WarnCardInfos: Warning codes
        /// 
        /// 2.MLIDCard: Malaysian ID Card
        /// - Name: Name
        /// - ID: ID number
        /// - Sex: Gender
        /// - Address: Address
        /// - Type: Document type
        /// - Birthday: Date of birth
        /// - Image: Card image
        /// - MyKadNumber: Number on the back of the Malaysian ID card (MyKad)
        /// - WarnCardInfos: Warning codes
        /// 
        /// 3.IndonesiaIDCard: Indonesian ID Card
        /// - NIK: ID number
        /// - Nama: Name
        /// - TempatTglLahir: Place / date of birth
        /// - JenisKelamin: Gender
        /// - GolDarah: Blood type
        /// - Alamat: Address
        /// - RTRW: Street
        /// - KelDesa: Village
        /// - Kecamatan: District
        /// - Agama: Religion
        /// - StatusPerkawinan: Marital status
        /// - Perkerjaan: Occupation
        /// - KewargaNegaraan: Nationality
        /// - BerlakuHingga: ID validity period (valid until)
        /// - IssuedDate: Date of issue
        /// - Provinsi: Province
        /// - Kota: City
        /// - Photo: Cropped portrait image
        /// - WarnCardInfos: Warning codes
        /// 
        /// 4.PhilippinesVoteID: Philippines Voter's ID
        /// - VIN: Voter's Identification Number
        /// - LastName: Last name
        /// - FirstName: First name
        /// - MiddleName: Middle name
        /// - Birthday: Date of birth
        /// - CivilStatus: marital status
        /// - Citizenship: Citizenship
        /// - Address: Address
        /// - PrecinctNo: Precinct number
        /// - HeadPortrait: Portrait photo 
        /// 
        /// 5.PhilippinesDrivingLicense: Philippines Driving License
        /// - HeadPortrait: Portrait photo
        /// - Name: Name
        /// - Nationality: Nationality
        /// - Sex: Gender
        /// - Address: Address
        /// - LicenseNo: License number
        /// - ExpiresDate: Expiry date
        /// - AgencyCode: Agency code
        /// - Birthday: Date of birth
        /// - BloodType: Blood type
        /// - Height: Height
        /// - Weight: Body weight
        /// - EyeColor: Eye color
        /// - DLCodes: Driving license category codes
        /// - Restrictions: Numeric restriction codes
        /// - Conditions: Additional driving conditions
        /// 
        /// 6.PhilippinesTinID: Philippines TIN ID
        /// - LicenseNumber: Document number
        /// - FullName: Full name
        /// - GivenName: Given name
        /// - MiddleName: Middle name
        /// - LastName: Last name
        /// - Birthday: Date of birth
        /// - IssueDate: Date of issue
        /// - RDO: Revenue District Office code
        /// - Address: Address
        /// - HeadPortrait: Portrait photo
        /// 
        /// 7.PhilippinesSSSID: Philippines SSS ID
        /// - LicenseNumber: Document number
        /// - FullName: Full name
        /// - GivenName: Given name
        /// - MiddleName: Middle name
        /// - LastName: Last name
        /// - Birthday: Date of birth
        /// - HeadPortrait: Portrait photo
        /// 
        /// 8.PhilippinesUMID: Philippines UMID
        /// - CRN: Common Reference Number
        /// - Surname: Surname
        /// - GivenName: Given name
        /// - MiddleName: Middle name
        /// - Sex: Gender
        /// - Birthday: Date of birth
        /// - Address: Address
        /// - HeadPortrait: Portrait photo
        /// 
        /// 9.InternationalIDPassport: Passports of the Hong Kong, Macao and Taiwan regions and foreign passports
        /// -  ID: ID number
        /// -   Surname: Surname
        /// -   GivEnName: Given name
        /// -   Name: Full name
        /// -   Type: Type
        /// -   DateOfBirth: Date of birth
        /// -   Sex: Gender
        /// -   IssuingCountry: Issuing country
        /// -   Nationality: Nationality
        /// -   DateOfExpiration: Expiry date
        /// -   CodeSet: First MRZ code line at the bottom
        /// -   CodeCrc: Second MRZ code line at the bottom
        /// -   Image: Portrait image in the document
        /// -   WarnCardInfos: Warning codes
        /// 
        /// 10.ThailandIDCard: Thai ID Card
        /// - ID: ID number
        /// - ThaiName: Name in Thai
        /// - EnFirstName: English first name
        /// - EnLastName: English last name
        /// - Birthday: Date of birth in Thai
        /// - EnBirthday: Date of birth in English
        /// - IssueDate: Date of issue in Thai
        /// - EnIssueDate: Date of issue in English
        /// - ExpirationDate: Date of expiry in Thai
        /// - EnExpirationDate: Date of expiry in English
        /// - Address: Address
        /// - Religion: Religion
        /// - SerialNumber: Serial number
        /// - PortraitImage: Portrait photo on the card
        /// - LaserID: laser ID
        /// - WarnCardInfos: Warning codes
        /// 
        /// 11.SingaporeIDCard: Singapore ID Card
        /// - ChName: Chinese name
        /// - EnName: English name
        /// - Sex: Gender
        /// - CountryOfBirth: Country of birth
        /// - Birthday: Date of birth
        /// - ID: ID number
        /// - Race: Race
        /// - Photo: Photo
        /// - WarnCardInfos: Warning codes
        /// 
        /// 12.MainlandIDCard: Mainland China ID Card
        /// - Name: Name
        /// - Sex: Gender
        /// - Nation: Ethnicity
        /// - Birth: Date of birth
        /// - Address: Address
        /// - IdNum: ID card number
        /// - PortraitImage: Portrait on the ID card
        /// - Authority: Issuing authority
        /// - ValidDate: Validity period of the document
        /// - WarnCardInfos: Warning codes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalCardInfo")]
        public string OriginalCardInfo{ get; set; }

        /// <summary>
        /// <p>Portrait matting in the document</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadImageBase64")]
        public string HeadImageBase64{ get; set; }

        /// <summary>
        /// <p>Base64 of the back image of the identity document</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardBackImageBase64")]
        public string CardBackImageBase64{ get; set; }

        /// <summary>
        /// Card verification status:
        /// PROCESSING: Verification is in progress.
        /// COMPLETED: Verification completed with no alerts.
        /// ABNORMAL: Verification completed with alerts raised.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardResultStatus")]
        public string CardResultStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IsPass", this.IsPass);
            this.SetParamSimple(map, prefix + "CardImageBase64", this.CardImageBase64);
            this.SetParamObj(map, prefix + "CardInfo.", this.CardInfo);
            this.SetParamObj(map, prefix + "NormalCardInfo.", this.NormalCardInfo);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
            this.SetParamSimple(map, prefix + "CardCutImageBase64", this.CardCutImageBase64);
            this.SetParamSimple(map, prefix + "CardBackCutImageBase64", this.CardBackCutImageBase64);
            this.SetParamArraySimple(map, prefix + "WarnCardInfos.", this.WarnCardInfos);
            this.SetParamSimple(map, prefix + "OriginalCardInfo", this.OriginalCardInfo);
            this.SetParamSimple(map, prefix + "HeadImageBase64", this.HeadImageBase64);
            this.SetParamSimple(map, prefix + "CardBackImageBase64", this.CardBackImageBase64);
            this.SetParamSimple(map, prefix + "CardResultStatus", this.CardResultStatus);
        }
    }
}

