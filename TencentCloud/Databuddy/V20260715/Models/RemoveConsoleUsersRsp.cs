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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class RemoveConsoleUsersRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Indicates whether the request has been processed. It is true even if some operations fail. For individual results, refer to SuccessUins/FailItems.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }

        /// <summary>
        /// <p>List of UINs of users that are successfully deleted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessUins")]
        public string[] SuccessUins{ get; set; }

        /// <summary>
        /// <p>List of failed items (Item is the user UIN, and FailReason is the failure reason).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailItems")]
        public CommonFailItem[] FailItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "SuccessUins.", this.SuccessUins);
            this.SetParamArrayObj(map, prefix + "FailItems.", this.FailItems);
        }
    }
}

