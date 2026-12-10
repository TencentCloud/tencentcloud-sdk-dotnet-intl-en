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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class RecognizeThaiIDCardOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID card number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public string ID{ get; set; }

        /// <summary>
        /// Name in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThaiName")]
        public string ThaiName{ get; set; }

        /// <summary>
        /// First name in English
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnFirstName")]
        public string EnFirstName{ get; set; }

        /// <summary>
        /// Last name in English
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnLastName")]
        public string EnLastName{ get; set; }

        /// <summary>
        /// Date of issue in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IssueDate")]
        public string IssueDate{ get; set; }

        /// <summary>
        /// Expiration date in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpirationDate")]
        public string ExpirationDate{ get; set; }

        /// <summary>
        /// Date of issue in English
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnIssueDate")]
        public string EnIssueDate{ get; set; }

        /// <summary>
        /// Expiration date in English
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnExpirationDate")]
        public string EnExpirationDate{ get; set; }

        /// <summary>
        /// Date of birth in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public string Birthday{ get; set; }

        /// <summary>
        /// Date of birth in English
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnBirthday")]
        public string EnBirthday{ get; set; }

        /// <summary>
        /// Religion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Religion")]
        public string Religion{ get; set; }

        /// <summary>
        /// Serial number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SerialNumber")]
        public string SerialNumber{ get; set; }

        /// <summary>
        /// Address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// Laser ID on the back of the card
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LaserID")]
        public string LaserID{ get; set; }

        /// <summary>
        /// Identity photo
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortraitImage")]
        public string PortraitImage{ get; set; }

        /// <summary>
        /// Card Warning Information
        /// 
        /// -9101 Alarm for covered certificate
        /// -9102 Alarm for photocopied certificate
        /// -9103 Alarm for photographed certificate
        /// -9104 Alarm for tamper certificate
        /// -9107 Alarm for reflective certificate
        /// -9108 Alarm for blurry certificate
        /// -9109 This capability is not enabled. Please contact customer support to activate the alert service
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarnCardInfos")]
        public long?[] WarnCardInfos{ get; set; }

        /// <summary>
        /// <p>This field is deprecated and will always return "1". It is not recommended for use.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedInfo")]
        [System.Obsolete]
        public string AdvancedInfo{ get; set; }

        /// <summary>
        /// The number of cards detected in the input image provided via ImageBase64 parameter.(Currently supported only in ap-bangkok region)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CardCount")]
        public long? CardCount{ get; set; }

        /// <summary>
        /// The card information field complete or not
        /// true: complete; false: incomplete
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsComplete")]
        public bool? IsComplete{ get; set; }

        /// <summary>
        /// First name in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThaiFirstName")]
        public string ThaiFirstName{ get; set; }

        /// <summary>
        /// Last name in Thai
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThaiLastName")]
        public string ThaiLastName{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "ThaiName", this.ThaiName);
            this.SetParamSimple(map, prefix + "EnFirstName", this.EnFirstName);
            this.SetParamSimple(map, prefix + "EnLastName", this.EnLastName);
            this.SetParamSimple(map, prefix + "IssueDate", this.IssueDate);
            this.SetParamSimple(map, prefix + "ExpirationDate", this.ExpirationDate);
            this.SetParamSimple(map, prefix + "EnIssueDate", this.EnIssueDate);
            this.SetParamSimple(map, prefix + "EnExpirationDate", this.EnExpirationDate);
            this.SetParamSimple(map, prefix + "Birthday", this.Birthday);
            this.SetParamSimple(map, prefix + "EnBirthday", this.EnBirthday);
            this.SetParamSimple(map, prefix + "Religion", this.Religion);
            this.SetParamSimple(map, prefix + "SerialNumber", this.SerialNumber);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "LaserID", this.LaserID);
            this.SetParamSimple(map, prefix + "PortraitImage", this.PortraitImage);
            this.SetParamArraySimple(map, prefix + "WarnCardInfos.", this.WarnCardInfos);
            this.SetParamSimple(map, prefix + "AdvancedInfo", this.AdvancedInfo);
            this.SetParamSimple(map, prefix + "CardCount", this.CardCount);
            this.SetParamSimple(map, prefix + "IsComplete", this.IsComplete);
            this.SetParamSimple(map, prefix + "ThaiFirstName", this.ThaiFirstName);
            this.SetParamSimple(map, prefix + "ThaiLastName", this.ThaiLastName);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

