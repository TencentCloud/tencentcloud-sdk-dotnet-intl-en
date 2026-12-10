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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DspmApproverStep : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// List of approvers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverUinSet")]
        public DspmUinUser[] ApproverUinSet{ get; set; }

        /// <summary>
        /// Approver
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverUin")]
        public string ApproverUin{ get; set; }

        /// <summary>
        /// Approval status. 0: Pending approval; 1: Approved; 2: Rejected
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Approval comments
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// Approval time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproveTime")]
        public string ApproveTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ApproverUinSet.", this.ApproverUinSet);
            this.SetParamSimple(map, prefix + "ApproverUin", this.ApproverUin);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "ApproveTime", this.ApproveTime);
        }
    }
}

