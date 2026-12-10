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

    public class ApprovePaymentMerchantBindingRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Platform ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// <p>Superapp ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// <p>Approval number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalNo")]
        public string ApprovalNo{ get; set; }

        /// <summary>
        /// <p>Approval status. Valid values: 10: Approved; 20: Rejected.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalType")]
        public ulong? ApprovalType{ get; set; }

        /// <summary>
        /// <p>Approval note.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApprovalNote")]
        public string ApprovalNote{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "ApprovalNo", this.ApprovalNo);
            this.SetParamSimple(map, prefix + "ApprovalType", this.ApprovalType);
            this.SetParamSimple(map, prefix + "ApprovalNote", this.ApprovalNote);
        }
    }
}

