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

    public class RecognizePhilippinesDrivingLicenseOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Base64 encoded result of portrait photo.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadPortrait")]
        public TextDetectionResult HeadPortrait{ get; set; }

        /// <summary>
        /// Full name of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public TextDetectionResult Name{ get; set; }

        /// <summary>
        /// Last name / surname of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastName")]
        public TextDetectionResult LastName{ get; set; }

        /// <summary>
        /// First name of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstName")]
        public TextDetectionResult FirstName{ get; set; }

        /// <summary>
        /// Middle name of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MiddleName")]
        public TextDetectionResult MiddleName{ get; set; }

        /// <summary>
        /// Nationality of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nationality")]
        public TextDetectionResult Nationality{ get; set; }

        /// <summary>
        /// Gender.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public TextDetectionResult Sex{ get; set; }

        /// <summary>
        /// Address of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public TextDetectionResult Address{ get; set; }

        /// <summary>
        /// Driver's license number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseNo")]
        public TextDetectionResult LicenseNo{ get; set; }

        /// <summary>
        /// Expiration date of the driver's license.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpiresDate")]
        public TextDetectionResult ExpiresDate{ get; set; }

        /// <summary>
        /// Code of the issuing agency.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgencyCode")]
        public TextDetectionResult AgencyCode{ get; set; }

        /// <summary>
        /// Date of birth of the license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birthday")]
        public TextDetectionResult Birthday{ get; set; }

        /// <summary>
        /// Blood type of the  license holder.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BloodType")]
        public TextDetectionResult BloodType{ get; set; }

        /// <summary>
        /// Height of the license holder, in metres as printed on the card (e.g. 1.69).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public TextDetectionResult Height{ get; set; }

        /// <summary>
        /// Weight of the license holder, in kilograms (e.g. 65).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public TextDetectionResult Weight{ get; set; }

        /// <summary>
        /// Eye color of the license holder (e.g. BLACK).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EyeColor")]
        public TextDetectionResult EyeColor{ get; set; }

        /// <summary>
        /// Driver's license codes indicating the vehicle categories the license holder is authorized to operate (e.g. A, A1, B, B1, B2, C, D, BE, CE).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DLCodes")]
        public TextDetectionResult DLCodes{ get; set; }

        /// <summary>
        /// Restrictions that limit the license holder's driving privileges, such as transmission type (AT / MT) or vehicle-class limits.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Restrictions")]
        public TextDetectionResult Restrictions{ get; set; }

        /// <summary>
        /// Driving conditions of the license holder (e.g. A = must wear glasses, D = daytime driving only).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Conditions")]
        public TextDetectionResult Conditions{ get; set; }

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
            this.SetParamObj(map, prefix + "HeadPortrait.", this.HeadPortrait);
            this.SetParamObj(map, prefix + "Name.", this.Name);
            this.SetParamObj(map, prefix + "LastName.", this.LastName);
            this.SetParamObj(map, prefix + "FirstName.", this.FirstName);
            this.SetParamObj(map, prefix + "MiddleName.", this.MiddleName);
            this.SetParamObj(map, prefix + "Nationality.", this.Nationality);
            this.SetParamObj(map, prefix + "Sex.", this.Sex);
            this.SetParamObj(map, prefix + "Address.", this.Address);
            this.SetParamObj(map, prefix + "LicenseNo.", this.LicenseNo);
            this.SetParamObj(map, prefix + "ExpiresDate.", this.ExpiresDate);
            this.SetParamObj(map, prefix + "AgencyCode.", this.AgencyCode);
            this.SetParamObj(map, prefix + "Birthday.", this.Birthday);
            this.SetParamObj(map, prefix + "BloodType.", this.BloodType);
            this.SetParamObj(map, prefix + "Height.", this.Height);
            this.SetParamObj(map, prefix + "Weight.", this.Weight);
            this.SetParamObj(map, prefix + "EyeColor.", this.EyeColor);
            this.SetParamObj(map, prefix + "DLCodes.", this.DLCodes);
            this.SetParamObj(map, prefix + "Restrictions.", this.Restrictions);
            this.SetParamObj(map, prefix + "Conditions.", this.Conditions);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

