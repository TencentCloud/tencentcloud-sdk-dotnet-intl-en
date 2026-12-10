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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeUsersForUserManagerRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Page number.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNo")]
        public long? PageNo{ get; set; }

        /// <summary>
        /// Number of entries per page.
        /// All records are queried by default. If the PageNo and PageSize settings are inappropriate, all records are queried.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// User list filter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserManagerFilter")]
        public UserManagerFilter UserManagerFilter{ get; set; }

        /// <summary>
        /// Whether keytab file information is needed, only effective for clusters with Kerberos enabled. The default value is false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedKeytabInfo")]
        public bool? NeedKeytabInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "PageNo", this.PageNo);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamObj(map, prefix + "UserManagerFilter.", this.UserManagerFilter);
            this.SetParamSimple(map, prefix + "NeedKeytabInfo", this.NeedKeytabInfo);
        }
    }
}

