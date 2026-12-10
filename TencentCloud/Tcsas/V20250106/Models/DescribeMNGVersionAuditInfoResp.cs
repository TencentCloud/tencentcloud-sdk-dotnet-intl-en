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

    public class DescribeMNGVersionAuditInfoResp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Approval number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditNo")]
        public string AuditNo{ get; set; }

        /// <summary>
        /// <p>Mini program appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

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
        /// <p>Mini program category.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPType")]
        public string MNPType{ get; set; }

        /// <summary>
        /// <p>Introduction.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPIntro")]
        public string MNPIntro{ get; set; }

        /// <summary>
        /// <p>Mini program version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersion")]
        public string MNPVersion{ get; set; }

        /// <summary>
        /// <p>Version description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionIntro")]
        public string MNPVersionIntro{ get; set; }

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
        /// <p>Approver.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditUser")]
        public string AuditUser{ get; set; }

        /// <summary>
        /// <p>Approval time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditTime")]
        public string AuditTime{ get; set; }

        /// <summary>
        /// <p>Approval status. Valid values: 0: Pending; 1: Processing; 2: Rejected; 3: Approved; 4: Cancelled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditStatus")]
        public long? AuditStatus{ get; set; }

        /// <summary>
        /// <p>Number of associated superapps.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPRelAppCount")]
        public long? MNPRelAppCount{ get; set; }

        /// <summary>
        /// <p>Age rating information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgeRatings")]
        public AgeRatingItem[] AgeRatings{ get; set; }

        /// <summary>
        /// <p>Superapp approval information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditAppList")]
        public DescribeMNGAuditListAppInfoResp[] AuditAppList{ get; set; }

        /// <summary>
        /// <p>Mini program version ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionId")]
        public long? MNPVersionId{ get; set; }

        /// <summary>
        /// <p>Whether it is an auto approval. Valid values: 0 (No), 1 (Yes).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoAudit")]
        public long? IsAutoAudit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AuditNo", this.AuditNo);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "MNPName", this.MNPName);
            this.SetParamSimple(map, prefix + "MNPIcon", this.MNPIcon);
            this.SetParamSimple(map, prefix + "MNPType", this.MNPType);
            this.SetParamSimple(map, prefix + "MNPIntro", this.MNPIntro);
            this.SetParamSimple(map, prefix + "MNPVersion", this.MNPVersion);
            this.SetParamSimple(map, prefix + "MNPVersionIntro", this.MNPVersionIntro);
            this.SetParamSimple(map, prefix + "ApplyUser", this.ApplyUser);
            this.SetParamSimple(map, prefix + "ApplyTime", this.ApplyTime);
            this.SetParamSimple(map, prefix + "AuditUser", this.AuditUser);
            this.SetParamSimple(map, prefix + "AuditTime", this.AuditTime);
            this.SetParamSimple(map, prefix + "AuditStatus", this.AuditStatus);
            this.SetParamSimple(map, prefix + "MNPRelAppCount", this.MNPRelAppCount);
            this.SetParamArrayObj(map, prefix + "AgeRatings.", this.AgeRatings);
            this.SetParamArrayObj(map, prefix + "AuditAppList.", this.AuditAppList);
            this.SetParamSimple(map, prefix + "MNPVersionId", this.MNPVersionId);
            this.SetParamSimple(map, prefix + "IsAutoAudit", this.IsAutoAudit);
        }
    }
}

