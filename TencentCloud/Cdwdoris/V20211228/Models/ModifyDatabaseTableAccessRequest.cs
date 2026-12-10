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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class ModifyDatabaseTableAccessRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Database name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Database")]
        public string Database{ get; set; }

        /// <summary>
        /// Permission list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Privileges")]
        public string[] Privileges{ get; set; }

        /// <summary>
        /// Operation type: GRANT or REVOKE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GrantOrRevoke")]
        public string GrantOrRevoke{ get; set; }

        /// <summary>
        /// InstanceId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Table name. If it is null, it indicates that the entire database is authorized.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Table")]
        public string Table{ get; set; }

        /// <summary>
        /// Role name, if authorized to the role
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// Use the user who has corresponding permissions for operations. If the TCHouse-D cluster uses a kernel account registered by a CAM user, you do not need to fill it in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// Password corresponding to the user. If the TCHouse-D cluster uses a kernel account registered by a CAM user, you do not need to fill it in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassWord")]
        public string PassWord{ get; set; }

        /// <summary>
        /// Catalog name, defaults to internal if not specified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// Machine Group, defaults to % if not specified.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhiteHost")]
        public string WhiteHost{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Database", this.Database);
            this.SetParamArraySimple(map, prefix + "Privileges.", this.Privileges);
            this.SetParamSimple(map, prefix + "GrantOrRevoke", this.GrantOrRevoke);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Table", this.Table);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "PassWord", this.PassWord);
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamSimple(map, prefix + "WhiteHost", this.WhiteHost);
        }
    }
}

