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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class DescribeMNPApprovalListData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Approval number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalNo")]
        public string ApprovalNo{ get; set; }

        /// <summary>
        /// <p>Superapp ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// <p>Approval status. Valid values: 0: Pending; 1: Processing; 2: Rejected; 3: Approved; 4: Cancelled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalStatus")]
        public long? ApprovalStatus{ get; set; }

        /// <summary>
        /// <p>Mini program appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Mini program version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersion")]
        public string MNPVersion{ get; set; }

        /// <summary>
        /// <p>Mini program version ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionId")]
        public long? MNPVersionId{ get; set; }

        /// <summary>
        /// <p>Applicant.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyUser")]
        public string ApplyUser{ get; set; }

        /// <summary>
        /// <p>Application time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyTime")]
        public string ApplyTime{ get; set; }

        /// <summary>
        /// <p>Mini program name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPName")]
        public string MNPName{ get; set; }

        /// <summary>
        /// <p>Mini program icon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPIcon")]
        public string MNPIcon{ get; set; }

        /// <summary>
        /// <p>Superapp name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationName")]
        public string ApplicationName{ get; set; }

        /// <summary>
        /// <p>Superapp icon.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationLogo")]
        public string ApplicationLogo{ get; set; }

        /// <summary>
        /// <p>Team ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamId")]
        public string TeamId{ get; set; }

        /// <summary>
        /// <p>Team name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeamName")]
        public string TeamName{ get; set; }

        /// <summary>
        /// <p>Mini program approval QR code URL.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPQrCodeUrl")]
        public string MNPQrCodeUrl{ get; set; }

        /// <summary>
        /// <p>Mini program category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPType")]
        public string MNPType{ get; set; }

        /// <summary>
        /// <p>Approver.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalUser")]
        public string ApprovalUser{ get; set; }

        /// <summary>
        /// <p>Approval time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalTime")]
        public string ApprovalTime{ get; set; }

        /// <summary>
        /// <p>Approval note.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalNote")]
        public string ApprovalNote{ get; set; }

        /// <summary>
        /// <p>Age rating information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgeRatings")]
        public AgeRatingItem[] AgeRatings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApprovalNo", this.ApprovalNo);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ApprovalStatus", this.ApprovalStatus);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "MNPVersion", this.MNPVersion);
            this.SetParamSimple(map, prefix + "MNPVersionId", this.MNPVersionId);
            this.SetParamSimple(map, prefix + "ApplyUser", this.ApplyUser);
            this.SetParamSimple(map, prefix + "ApplyTime", this.ApplyTime);
            this.SetParamSimple(map, prefix + "MNPName", this.MNPName);
            this.SetParamSimple(map, prefix + "MNPIcon", this.MNPIcon);
            this.SetParamSimple(map, prefix + "ApplicationName", this.ApplicationName);
            this.SetParamSimple(map, prefix + "ApplicationLogo", this.ApplicationLogo);
            this.SetParamSimple(map, prefix + "TeamId", this.TeamId);
            this.SetParamSimple(map, prefix + "TeamName", this.TeamName);
            this.SetParamSimple(map, prefix + "MNPQrCodeUrl", this.MNPQrCodeUrl);
            this.SetParamSimple(map, prefix + "MNPType", this.MNPType);
            this.SetParamSimple(map, prefix + "ApprovalUser", this.ApprovalUser);
            this.SetParamSimple(map, prefix + "ApprovalTime", this.ApprovalTime);
            this.SetParamSimple(map, prefix + "ApprovalNote", this.ApprovalNote);
            this.SetParamArrayObj(map, prefix + "AgeRatings.", this.AgeRatings);
        }
    }
}

