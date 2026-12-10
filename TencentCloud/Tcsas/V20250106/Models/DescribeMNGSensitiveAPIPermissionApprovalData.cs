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

    public class DescribeMNGSensitiveAPIPermissionApprovalData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>API ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIId")]
        public string APIId{ get; set; }

        /// <summary>
        /// <p>API method.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIMethod")]
        public string APIMethod{ get; set; }

        /// <summary>
        /// <p>Reason for request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyReason")]
        public string ApplyReason{ get; set; }

        /// <summary>
        /// <p>Reason for rejection.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RejectReason")]
        public string RejectReason{ get; set; }

        /// <summary>
        /// <p>Approval status. Valid values: 20: Rejected; 30: Approved.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalStatus")]
        public long? ApprovalStatus{ get; set; }

        /// <summary>
        /// <p>API feature description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIDesc")]
        public string APIDesc{ get; set; }

        /// <summary>
        /// <p>API type. Valid values: 1: System; 2: Custom.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("APIType")]
        public long? APIType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "APIId", this.APIId);
            this.SetParamSimple(map, prefix + "APIMethod", this.APIMethod);
            this.SetParamSimple(map, prefix + "ApplyReason", this.ApplyReason);
            this.SetParamSimple(map, prefix + "RejectReason", this.RejectReason);
            this.SetParamSimple(map, prefix + "ApprovalStatus", this.ApprovalStatus);
            this.SetParamSimple(map, prefix + "APIDesc", this.APIDesc);
            this.SetParamSimple(map, prefix + "APIType", this.APIType);
        }
    }
}

