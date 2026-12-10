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

namespace TencentCloud.Tcaplusdb.V20190823.Models
{
    using System.Collections.Generic;

    public class ModifyClusterPasswordRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ID of the cluster for which to modify the password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// Old cluster password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldPassword")]
        public string OldPassword{ get; set; }

        /// <summary>
        /// Expected expiration time of old cluster password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldPasswordExpireTime")]
        public string OldPasswordExpireTime{ get; set; }

        /// <summary>
        /// New cluster password, which must contain lowercase letters (a-z), uppercase letters (A-Z), and digits (0-9).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewPassword")]
        public string NewPassword{ get; set; }

        /// <summary>
        /// Update mode. 1: updates password, 2: updates old password expiration time. Default value: 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "OldPassword", this.OldPassword);
            this.SetParamSimple(map, prefix + "OldPasswordExpireTime", this.OldPasswordExpireTime);
            this.SetParamSimple(map, prefix + "NewPassword", this.NewPassword);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
        }
    }
}

