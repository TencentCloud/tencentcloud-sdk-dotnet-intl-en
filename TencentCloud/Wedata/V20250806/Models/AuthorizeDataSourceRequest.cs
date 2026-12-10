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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class AuthorizeDataSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data source ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSourceId")]
        public string DataSourceId{ get; set; }

        /// <summary>
        /// Authorize the target project id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthProjectId")]
        public string AuthProjectId{ get; set; }

        /// <summary>
        /// List of users in the authorized project, format: project id_user id.
        /// Can only select either the AuthProjectId parameter.
        /// Authorize multiple objects. the project id must be consistent.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthUsers")]
        public string[] AuthUsers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataSourceId", this.DataSourceId);
            this.SetParamSimple(map, prefix + "AuthProjectId", this.AuthProjectId);
            this.SetParamArraySimple(map, prefix + "AuthUsers.", this.AuthUsers);
        }
    }
}

