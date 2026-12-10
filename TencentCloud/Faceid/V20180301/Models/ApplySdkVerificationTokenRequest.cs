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

    public class ApplySdkVerificationTokenRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The verification mode. Valid values:
        /// 1: OCR + liveness detection + face comparison
        /// 2: Liveness detection + face comparison
        /// 3: Liveness detection
        /// 4: OCR
        /// Default value: 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckMode")]
        public long? CheckMode{ get; set; }

        /// <summary>
        /// The security level of the verification. Valid values:
        /// 1: Video-based liveness detection
        /// 2: Motion-based liveness detection
        /// 3: Reflection-based liveness detection
        /// 4: Motion- and reflection-based liveness detection
        /// Default value: 4
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityLevel")]
        public long? SecurityLevel{ get; set; }

        /// <summary>
        /// Specifies the identity document type used for authentication. Valid values:
        /// 
        /// 1. HK (default): Hong Kong (China) Identity Card.
        /// 2. ML: Malaysia Identity Card.
        /// 3. IndonesiaIDCard: Indonesia Identity Card.
        /// 4. PhilippinesVoteID: Philippines Voter's ID.
        /// 5. PhilippinesDrivingLicense: Philippines Driving License.
        /// 6. PhilippinesTinID: Philippines TIN ID.
        /// 7. PhilippinesSSSID: Philippines SSS ID.
        /// 8. PhilippinesUMID: Philippines UMID.
        /// 9. MLIDPassport: Passports of Hong Kong (China), Macao (China), and Taiwan (China), as well as overseas regions.
        /// 10. ThailandIDCard: Thailand Identity Card.
        /// 11. MainlandIDCard: Chinese Mainland Identity Card.
        /// 12. SingaporeIDCard: Singapore Identity Card.
        /// 13. HMTPermit: Travel Permit for Hong Kong (China), Macao (China), and Taiwan (China).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardType")]
        public string IdCardType{ get; set; }

        /// <summary>
        /// The Base64-encoded value of the photo to compare, which is required only when `CheckMode` is set to `2`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CompareImage")]
        public string CompareImage{ get; set; }

        /// <summary>
        /// Whether ID card authentication is required. If not, only document OCR will be performed. Currently, authentication is available only when the value of `IdCardType` is `HK`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedVerifyIdCard")]
        [System.Obsolete]
        public bool? NeedVerifyIdCard{ get; set; }

        /// <summary>
        /// Whether to forbid the modification of the OCR result by users. Default value: `false` (modification allowed). 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableChangeOcrResult")]
        public bool? DisableChangeOcrResult{ get; set; }

        /// <summary>
        /// Whether to disable the OCR warnings. Default value: `false` (not disable), where OCR warnings are enabled and the OCR result will not be returned if there is a warning.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableCheckOcrWarnings")]
        public bool? DisableCheckOcrWarnings{ get; set; }

        /// <summary>
        /// Customize which alarm codes to block. If left blank, all alarm codes will be blocked by default.
        /// Optional alarm codes are: -9101 (occlusion or incomplete border), -9102 (photocopying), -9103 (screen capture by camera), -9104 (image editing/PS modification), -9107 (glare/reflection), -9108 (blurriness), -8101 (information format check),-8102(information consistency check).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedWarningCodes")]
        public long?[] SelectedWarningCodes{ get; set; }

        /// <summary>
        /// A passthrough field, which is returned together with the verification result and can contain up to 1,024 bits.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extra")]
        public string Extra{ get; set; }

        /// <summary>
        /// BASIC: Basic version (Default).
        /// ENHANCED: Enhance version, enable additional output of device risk level field.
        /// PRO: Pro version, enable additional output of attack type fields.
        /// PLUS: Plus version, enable additional output of device risk level and attack type fields.
        /// Please contact us to access enhance version & plus version.	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkVersion")]
        public string SdkVersion{ get; set; }

        /// <summary>
        /// This interface is used to control th action sequences.
        /// Action types are as follows:
        /// "blink"
        /// "mouth"
        /// "nod"
        /// "shake"
        /// You can choose 1-2 actions out of the four.
        /// Single action example: "blink"
        /// Multiple action example: "blink,mouth"
        /// The default value is blink. The different action types passed in this parameter take effect only when the SecurityLevel is 2 or 4; otherwise, the interface reports an error.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionList")]
        public string ActionList{ get; set; }

        /// <summary>
        /// Whether expired identity documents are permitted to proceed to the liveness detection process. This parameter only takes effect when the document type is Hong Kong Identity Card (HKID).
        /// true (default value): Expired HKID is allowed to enter the liveness process.
        /// false : Expired HKID is rejected and cannot enter the liveness process.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowExpiredDocument")]
        public bool? AllowExpiredDocument{ get; set; }

        /// <summary>
        /// <p>Controls visibility of the final result page</p><p>Enumeration values:</p><ul><li>true: Do not display the result page</li><li>false: Display the result page</li></ul><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipResultPage")]
        public bool? SkipResultPage{ get; set; }

        /// <summary>
        /// <p>Identified fields displayed during document OCR</p><p>Parameter format: ["ChineseName","FullName"]</p><p>Input constraints: <strong>Supported field names by document type:</strong><br><strong>HK (Hong Kong Identity Card):</strong> "ChineseName","FullName","LicenseNumber","Birthday","Sex", "IssuedDate", "Permanent", "Symbol", "CurrentIssueDate"<br><strong>ML (Malaysia Identity Card):</strong> "FullName","LicenseNumber","Sex", "Birthday", "Type", "FormattedAddress"<br><strong>IndonesiaIDCard (Indonesia Identity Card):</strong> "LicenseNumber","FullName","Sex", "Birthday", "FormattedAddress", "Nationality", "DueDate", "IssuedDate", "Street", "Village","Area","Province","City","MaritalStatus", "BloodType", "Religion", "Occupation"<br><strong>PhilippinesVoteID (Philippines Voter's ID):</strong> "FirstName","LastName","Birthday"<br><strong>PhilippinesDrivingLicense (Philippines Driving License):</strong> "LastName","FirstName","MiddleName","Sex","Birthday"<br><strong>PhilippinesTinID (Philippines TIN ID):</strong> "LicenseNumber", "FullName", "Birthday"<br><strong>PhilippinesSSSID (Philippines SSS ID):</strong> "LicenseNumber", "FullName", "Birthday"<br><strong>PhilippinesUMID (Philippines UMID):</strong> "Surname", "MiddleName", "GivenName", "Sex", "Birthday"<br><strong>MLIDPassport (Passports of Hong Kong, Macao, Taiwan and overseas regions):</strong> "LicenseNumber","FullName", "Surname", "GivenName", "Birthday", "Sex","DateOfExpiration","IssuingCountry"<br><strong>ThailandIDCard (Thailand Identity Card):</strong> "FullName", "LastName", "FirstName", "FormattedAddress", "LicenseNumber", "Birthday", "ExpirationDate", "IssuedDate", "RegistrationNumber", "Religion", "ThaiBirthday", "ThaiExpirationDate", "ThaiIssueDate"<br><strong>MainlandIDCard (Chinese Mainland Identity Card):</strong> "LicenseNumber", "FullName", "Sex", "Nation", "Birthday", "FormattedAddress"<br><strong>SingaporeIDCard (Singapore Identity Card):</strong> "ChineseName","Sex","Birthday","LicenseNumber","Nationality","FullName","Address"<br><strong>HMTPermit (Mainland Travel Permit for Hong Kong and Macao Residents / Mainland Travel Permit for Taiwan Residents):</strong> "Name", "EnglishName", "Sex", "Number", "ValidDate", "Birthday"</p><p>If no fields are specified, all identified fields will be displayed by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardOcrDisplayFields")]
        public string[] CardOcrDisplayFields{ get; set; }

        /// <summary>
        /// <p>Liveness retry attempts</p><p>Value range: [1, 5]</p><p>Default value: 5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryLimit")]
        public long? RetryLimit{ get; set; }

        /// <summary>
        /// <p>Enable multi-image anti-spoofing for single-angle Identity Document Recognition</p><p>Default value: false</p><p>true - Enabled; false - Disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableForgeryDetectionImages")]
        public bool? EnableForgeryDetectionImages{ get; set; }

        /// <summary>
        /// Encrypted metadata generated by the SDK
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaData")]
        public string MetaData{ get; set; }

        /// <summary>
        /// <p>Controls visibility of the launch page</p><p>Enumeration values:</p><ul><li>true: Do not display the launch page</li><li>false: Display the launch page</li></ul><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipLaunchPage")]
        public bool? SkipLaunchPage{ get; set; }

        /// <summary>
        /// <p>Controls visibility of the information confirmation page </p><p>Enumeration values:</p><ul><li>true: Do not display the information confirmation page</li><li>false: Display the information confirmation page</li></ul><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipOcrConfirmPage")]
        public bool? SkipOcrConfirmPage{ get; set; }

        /// <summary>
        /// <p>Controls whether to hide the top progress bar across all pages of the entire process </p><p>Enumeration values:</p><ul><li>true: Do not display the progress bar</li><li>false: Display the progress bar</li></ul><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HideProgressBar")]
        public bool? HideProgressBar{ get; set; }

        /// <summary>
        /// <p>Whether uploading photos from the album is permitted for verification during the ID validation phase (prohibited when single-angle multi-image forgery detection is enabled)
        ///  </p><p>Enumeration values:</p><ul><li>true: Album photo upload for verification enabled</li><li>false: Album photo upload for verification disabled</li></ul><p>Default value: false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowUploadPhoto")]
        public bool? AllowUploadPhoto{ get; set; }

        /// <summary>
        /// <p>Whether to enable Bank of Thailand-specific background detection.<br>This parameter requires whitelist activation; please contact us to request access before it can take effect.</p><p>Default value: false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableBotBgDetection")]
        public bool? EnableBotBgDetection{ get; set; }

        /// <summary>
        /// OCR Auto Capture Mode Timeout (ms)
        /// Value Range: [5000, 180000]
        /// Default Value: 20000
        /// Values less than 5000 will be clamped to 5000; values greater than 180000 will be clamped to 180000
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrAutoDetectTimeout")]
        public long? OcrAutoDetectTimeout{ get; set; }

        /// <summary>
        /// OCR Capture Mode
        /// Enum Values:
        /// <li>OCR_DETECT_MANUAL: Manual capture mode. Recognition starts after the user taps to take a photo.</li>
        /// <li>OCR_DETECT_AUTO_MANUAL: Auto recognition mode. The system performs automatic recognition; fallback to manual photo capture is available upon recognition timeout.</li>
        /// <li>OCR_DETECT_AUTO: Auto-only recognition mode. The system performs automatic recognition; no fallback to manual photo capture upon recognition timeout.</li>
        /// <li>OCR_DETECT_AUTO_MULTI: Multi-shot auto-only recognition mode. The system automatically captures multiple document images with flash enabled.
        /// Default Value: OCR_DETECT_AUTO_MANUAL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrModeType")]
        public string OcrModeType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CheckMode", this.CheckMode);
            this.SetParamSimple(map, prefix + "SecurityLevel", this.SecurityLevel);
            this.SetParamSimple(map, prefix + "IdCardType", this.IdCardType);
            this.SetParamSimple(map, prefix + "CompareImage", this.CompareImage);
            this.SetParamSimple(map, prefix + "NeedVerifyIdCard", this.NeedVerifyIdCard);
            this.SetParamSimple(map, prefix + "DisableChangeOcrResult", this.DisableChangeOcrResult);
            this.SetParamSimple(map, prefix + "DisableCheckOcrWarnings", this.DisableCheckOcrWarnings);
            this.SetParamArraySimple(map, prefix + "SelectedWarningCodes.", this.SelectedWarningCodes);
            this.SetParamSimple(map, prefix + "Extra", this.Extra);
            this.SetParamSimple(map, prefix + "SdkVersion", this.SdkVersion);
            this.SetParamSimple(map, prefix + "ActionList", this.ActionList);
            this.SetParamSimple(map, prefix + "AllowExpiredDocument", this.AllowExpiredDocument);
            this.SetParamSimple(map, prefix + "SkipResultPage", this.SkipResultPage);
            this.SetParamArraySimple(map, prefix + "CardOcrDisplayFields.", this.CardOcrDisplayFields);
            this.SetParamSimple(map, prefix + "RetryLimit", this.RetryLimit);
            this.SetParamSimple(map, prefix + "EnableForgeryDetectionImages", this.EnableForgeryDetectionImages);
            this.SetParamSimple(map, prefix + "MetaData", this.MetaData);
            this.SetParamSimple(map, prefix + "SkipLaunchPage", this.SkipLaunchPage);
            this.SetParamSimple(map, prefix + "SkipOcrConfirmPage", this.SkipOcrConfirmPage);
            this.SetParamSimple(map, prefix + "HideProgressBar", this.HideProgressBar);
            this.SetParamSimple(map, prefix + "AllowUploadPhoto", this.AllowUploadPhoto);
            this.SetParamSimple(map, prefix + "EnableBotBgDetection", this.EnableBotBgDetection);
            this.SetParamSimple(map, prefix + "OcrAutoDetectTimeout", this.OcrAutoDetectTimeout);
            this.SetParamSimple(map, prefix + "OcrModeType", this.OcrModeType);
        }
    }
}

