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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class CreateDatabaseRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Workspace ID. It must belong to the current account.</p><p>Makers site ID. The site guard is used to confirm that the site belongs to the current account.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>Database name. It must be 1–31 characters long, start with a lowercase letter, and contain only lowercase letters, digits, or underscores. Reserved words are not allowed.</p><p>Database name. It can contain up to 31 characters and must match ^[a-z][a-z0-9_]{0,30}$. Reserved words are not allowed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Database region: ap-guangzhou or ap-singapore. It cannot be replaced by the common parameter Region.</p><p>Region where the database resides. Valid values: ap-guangzhou and ap-singapore.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseRegion")]
        public string DatabaseRegion{ get; set; }

        /// <summary>
        /// <p>ID of the project to bind. If omitted, no project is bound.</p><p>Project ID. If not specified, no project is bound. If specified, the project is bound after the database becomes READY, and the alias defaults to Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>Binding alias. It takes effect only when ProjectId is specified. Default value: Name. It must be unique within the same project.</p><p>It takes effect only when ProjectId is also specified. Default value: Name. It must match ^[A-Za-z][A-Za-z0-9_]{0,62}$ and be unique within the same project.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// <p>Display name. It can contain up to 128 characters. Default value: Name.</p><p>Display name. It can contain up to 128 characters. Default value: Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DatabaseRegion", this.DatabaseRegion);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
        }
    }
}

